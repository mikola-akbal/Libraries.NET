using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Потоки;

namespace Сеть
{
	/// <summary>
	/// Высокопроизводительный TCP сокет
	/// </summary>
	/// 
	/// <remarks>
	/// Высокопроизводительный Дуал-Стековый (Dual-Stack) TCP Сокет.
	/// 
	/// Реализован высокопроизводительный приём входящих соединений.
	/// </remarks>
	public class Высокопроизводительный_Tcp_Сокет : IDisposable
	{
		/// <summary>
		/// Сокет, являющийся скудным ресурсом - пространство портов очень небольшое
		/// </summary>
		private readonly Сокет Сокет;




		/// <summary>
		/// Пул Сокетов, используемых для приёма новых соединений.
		/// Скудным ресурсом не является - в этот пул возвращаются Сокеты, используемые повторно.
		/// После вызова DisconnectAsync(ReuseSocket: true) - все они привязаны к одному и тому же локальному порту.
		/// </summary>
		private readonly Конкурентный_Пул<Сокет> Пул_Приёма_Соединений = new Конкурентный_Пул<Сокет>();




		/// <summary>
		/// Создаёт Высокопроизводительный Tcp Сокет
		/// </summary>
		public Высокопроизводительный_Tcp_Сокет()
		{
			Сокет = new Сокет(ProtocolType.Tcp);
		}




		/// <summary>
		/// Привязывает сокет к указанной локальной точке
		/// </summary>
		public void Привязать(IPEndPoint Локальная_Конечная_Точка)
		{
			Сокет.Bind(Локальная_Конечная_Точка);
		}




		/// <summary>
		/// Привязывает сокет к произвольной локальной точке
		/// </summary>
		public void Привязать()
		{
			Сокет.Привязать();
		}




		/* Текущее количество асинхронных запросов на приём входящих соединений
		 * 
		 * После вызова AcceptAsync() значение этого поля увеличиваееца на единицу
		 * При вызове коллбэка AcceptCompleted() значение поля уменьшается на единицу
		 * 
		 * Т.е. это поле показывает какое количество асинхронных запросов в данный момент времени
		 * находится в сокете в ожидании следующего входящего соединения
		 * 
		 * Это поле является пробником, позволяющим судить о необходимости увеличения
		 * числа параллельных асинхронных запросов, когда количество соединений растёт
		 * 
		 * Чтобы не быть узким местом, это число никогда не должно снижаться до нуля
		*/
		private int CurrentAcceptRequestCount = 0;




		/* Счётчик, в котором фиксируются случаи,
		 * когда количество асинхронных запросов на приём входящих соединений достигло нуля
		 * 
		 * Позволяет судить о необходимости увеличения количества параллельных запросов
		*/
		private Int64 AcceptRequestCountBecameZeroField = 0;

		/// <summary>
		/// Возвращает число случаев, когда количество асинхронных запросов на приём входящих соединений достигло нуля
		/// </summary>
		/// 
		/// <remarks>
		/// Позволяет судить о необходимости увеличения количества параллельных запросов
		/// </remarks>
		public Int64 AcceptRequestCountBecameZero
		{
			get
			{
				return AcceptRequestCountBecameZeroField;
			}
		}




		/* Минимальное количество асинхронных запросов на приём входящих соединений,
		 * зафиксированное за всё время работы с текущим экземпляром
		*/
		private int MinimalAcceptRequestCountField = int.MaxValue;

		/// <summary>
		/// Возвращает минимальное количество асинхронных запросов на приём входящих соединений,
		/// зафиксированное за всё время работы с текущим экземпляром
		/// </summary>
		public int MinimalAcceptRequestCount
		{
			get
			{
				return MinimalAcceptRequestCountField;
			}
		}




		/// <summary>
		/// Начинает прослушивание запросов на входящие соединения
		/// </summary>
		/// 
		/// <param name="BackLog">Максимальная длина очереди входящих соединений</param>
		/// 
		/// <remarks>
		/// Сокет должен быть привязан к локальной точке (Bound).
		/// Максимальное значение BackLog ограничивается ОС.
		/// Если указать бОльшее значение BackLog - будет использоваться максимальное, определяемое ОС.
		/// </remarks>
		public void Listen(int BackLog)
		{
			// Помещаем сокет в прослушивающее состояние
			Сокет.Listen(BackLog);
		}




		// Пользовательская функция-коллбэк, вызываемая для каждого принятого входящего соединения
		private Accept_Completed_Callback Accept_Completed_Callback;

		/// <summary>
		/// Запускает приём входящих соединений
		/// </summary>
		/// 
		/// <param name="Accept_Request_Count">Количество параллельных асинхронных запросов на приём входящих соединений.
		/// Чем выше загруженность Сервера - тем больше число запросов требуется.
		/// Смотри MinimalAcceptRequestCount, AcceptRequestCountBecameZero.</param>
		/// 
		/// <param name="Accept_Completed_Callback">Пользовательская функция-коллбэк,
		/// вызываемая для каждого принятого входящего соединения</param>
		public void Запустить_Приём_Входящих_Соединений(int Accept_Request_Count, Accept_Completed_Callback Accept_Completed_Callback)
		{
			this.Accept_Completed_Callback = Accept_Completed_Callback;

			for (int Индекс = 0; Индекс < Accept_Request_Count; Индекс++)
			{
				var SocketAsyncEventArgs = new SocketAsyncEventArgs();

				SocketAsyncEventArgs.Completed += new EventHandler<SocketAsyncEventArgs>(Приём_Завершён);

				// Сокет создаём сразу - это сэкономит время при приёме входящего соединения
				SocketAsyncEventArgs.AcceptSocket = new Сокет(ProtocolType.Tcp);

				bool Асинхронно = Сокет.AcceptAsync(SocketAsyncEventArgs);

				System.Threading.Interlocked.Increment(ref CurrentAcceptRequestCount);

				if (!Асинхронно)
				{
					/* Чтобы не задерживать возврат из StartAccept(),
					 * обработку синхронно принятых соединений поручаем пулу потоков
					 * 
					 * Рекурсивные вызовы метода AcceptCompleted() могут задержать возврат из StartAccept(),
					 * и помешать запуску Сервера,
					 * могут задержать вызов очередного AcceptAsync(), и замедлить запуск
					*/
					ThreadPool.QueueUserWorkItem(AcceptCompletedStartTask, SocketAsyncEventArgs);
				}
			}
		}

		// Метод задачи, запускаемой только из StartAccept() для избежания рекурсивных вызовов AcceptCompleted()
		private void AcceptCompletedStartTask(object Parameter)
		{
			try
			{
				var SocketAsyncEventArgs = Parameter as SocketAsyncEventArgs;
				Приём_Завершён(null, SocketAsyncEventArgs);
			}
			/* Отлавливаем ВСЕ исключения - ДЛЯ ТОГО, чтобы асинхронная задача всегда завершалась корректно
			 * и не было нужды проверять вложенные исключения
			 * 
			 * Если не проверять вложенные исключения, возникшие в асинхронных задачах, то их не видно,
			 * но, когда Task будет собираться сборщиком мусора, процесс может быть завершён
			*/
			catch { }
		}




		/* Метод, эквивалентный вызову
		 * 
		 * bool Асинхронно = Socket.AcceptAsync(SocketAsyncEventArgs);
		 * 
		 * но с отлавливанием исключения SocketException в цикле
		 * 
		 * В случае возникновения исключения SocketException,
		 * метод делает вызов Socket.AcceptAsync() снова и снова
		 * Через определённое число попыток начинает делать паузу между попытками
		 * 
		 * Предназначен для вызова из AcceptCompleted() во избежание нежелательных эффектов этого исключения в этом методе
		 * В AcceptCompleted() в случае этого исключения делать возврат нежелательно, поскольку исключение может возникнуть
		 * в процессе работы, и это уменьшит количество параллельных запросов на приём входящих соединений
		 * Пропускать это исключение на обработку выше по стеку тоже нежелательно, поскольку AcceptCompleted() - это коллбэк
		 * и вышележащего кода просто нет: SocketException, не обработанное здесь, приведёт к завершению процесса
		 * 
		 * Поэтому выбран метод циклического вызова, в надежде, что ошибка исчезнет
		 * В случае закрытия сокета этот цикл прекратится по причине выбрасывания ObjectDisposedException
		 * 
		 * Использовать асинхронный метод и асинхронную задержку Task.Delay() не получается по той причине,
		 * что создания Task будут вносить постоянные задержки в работу коллбэка
		 * Поэтому, используются Thread.Yield() и Thread.Sleep()
		 * На деле это может привести к тому, что какой-то или какие-то (вплоть до числа параллельных запросов на приём)
		 * из потоков, принадлежащих пулу потоков, могут оказаться занятыми только одной задачей вращения в этом цикле
		 * Но. За всё время тестирования не было выявлено ни единого исключения SocketException, что говорит о том,
		 * происходит это нечасто. А максимальное число потоков в пуле потоков велико - больше 32 тысяч, и они создаются
		 * динамически в случае нехватки. Т.е. если какой-то из потоков окажется занят этим циклом, его нехватка будет
		 * компенсирована созданием нового потока автоматически.
		*/
		private bool Принять_Async_Отлавливая_SocketException_В_Цикле(SocketAsyncEventArgs SocketAsyncEventArgs)
		{
			// Счётчик числа итераций
			UInt64 Counter = 0;

			while (true)
			{
				bool Асинхронно;

				try
				{
					// Делаем вызов AcceptAsync()
					Асинхронно = Сокет.AcceptAsync(SocketAsyncEventArgs);
				}

				// Отлавливаем SocketException
				catch (SocketException)
				{
					// Первые попытки повторения делаем немедленно
					if (Counter < 10)
					{
						// Без задержек
					}
					// Следующая фаза попыток - перед повторением передача управления другому потоку
					else if (Counter < 100)
					{
						Thread.Yield();
					}
					// Следующая фаза попыток - перед повторением поток засыпает на малое время
					else if (Counter < 1000)
					{
						Thread.Sleep(1); // ms
					}
					// Следующая фаза попыток - перед повторением поток засыпает на среднее время
					else if (Counter < 10000)
					{
						Thread.Sleep(10); // ms
					}
					// Всё остальное время - перед повторением поток засыпает на долгое время
					else
					{
						Thread.Sleep(100); // ms
					}

					Counter++;
					continue;
				}

				return Асинхронно;
			}
		}




		// Метод, вызываемый при завершении асинхронной операции принятия входящего соединения
		private void Приём_Завершён(object Sender, SocketAsyncEventArgs SocketAsyncEventArgs)
		{
			/* Если операция приёма входящих соединений была отменена вследствие закрытия сокета, возвращаем управление
			 * 
			 * SocketError.OperationAborted - 995 - The overlapped operation was aborted due to the closure of the Socket
			*/
			if (SocketAsyncEventArgs.SocketError == SocketError.OperationAborted)
			{
				return;
			}

			// Уменьшаем счётчик вызовов AcceptAsync()
			int DecrementedValue = System.Threading.Interlocked.Decrement(ref CurrentAcceptRequestCount);

			/* Если счётчик вызовов AcceptAsync() достиг нуля,
			 * увеличиваем счётчик достижений нуля
			*/
			if (DecrementedValue <= 0)
			{
				System.Threading.Interlocked.Increment(ref AcceptRequestCountBecameZeroField);
			}

			// Если счётчик меньше минимального, сохраняем значение как минимальное
			Потоки.Interlocked.CompareExchangeGreater(ref MinimalAcceptRequestCountField, DecrementedValue, DecrementedValue);

			// Сокет принятого соединения
			var AcceptSocket = SocketAsyncEventArgs.AcceptSocket as Сокет;

			/* Если входящее соединение успешно принято, вызываем пользовательский коллбэк,
			 * передавая в него сокет принятого соединения
			*/
			if (SocketAsyncEventArgs.SocketError == SocketError.Success)
			{
				// Пользовательский код забирает сокет принятого соединения
				Accept_Completed_Callback(AcceptSocket);
			}
			// Если возникла ошибка, закрываем сокет
			else
			{
				/* Закрываем сокет без вызова Shutdown() и Disconnect() по той причине,
				 * что у этих методов неопределённое поведение - для несоединённых сокетов эти вызовы могут просто зависнуть
				*/
				AcceptSocket.Close();
			}

			// Берём из пула сокет для приёма нового соединения
			// Если пул пустой - создаём

			Сокет Новый_Сокет;

			if (!Пул_Приёма_Соединений.Выдать(out Новый_Сокет))
			{
				Новый_Сокет = new Сокет(ProtocolType.Tcp);
			}

			// Назначаем этот сокет для приёма нового соединения
			SocketAsyncEventArgs.AcceptSocket = Новый_Сокет;

			bool Асинхронно;
			try
			{
				// Делаем новый вызов AcceptAsync(), используя тот же объект SocketAsyncEventArgs
				// Вызов делаем в цикле, отлавливая исключения SocketException
				Асинхронно = Принять_Async_Отлавливая_SocketException_В_Цикле(SocketAsyncEventArgs);
			}
			/* Отлавливаем случаи, когда уже вызван Dispose()
			 * Сокет уже закрыт - просто возвращаем управление
			*/
			catch (ObjectDisposedException)
			{
				return;
			}

			// Увеличиваем счётчик вызовов AcceptAsync()
			System.Threading.Interlocked.Increment(ref CurrentAcceptRequestCount);

			// Если вызов завершён синхронно, вызываем этот же коллбэк рекурсивно
			if (!Асинхронно)
			{
				Приём_Завершён(null, SocketAsyncEventArgs);
			}
		}




		/// <summary>
		/// Возвращает сокет в пул сокетов для принятия новых соединений.
		/// Сокет должен быть подготовлен для повторного использования вызовом DisconnectAsync(ReuseSocket:true).
		/// </summary>
		public void Вернуть_Сокет_В_Пул_Приёма_Соединений(Сокет Сокет)
		{
			Пул_Приёма_Соединений.Вернуть(Сокет);
		}




		/// <summary>
		/// Закрывает сокет
		/// </summary>
		public void Закрыть()
		{
			Dispose();
		}





		/// <summary>
		/// Освобождает управляемые и неуправляемые ресурсы
		/// </summary>
		public void Dispose()
		{
			// Освобождаем управляемые и неуправляемые ресурсы
			Dispose(true);

			// Подавляем вызов финализатора сборщиком мусора для этого объекта
			// Если финализатора нет, вызов не имеет эффекта
			GC.SuppressFinalize(this);
		}

		private bool Disposed = false;

		// Если Disposing равно true, вызов произведён из Dispose()
		// Если Disposing равно false, вызов произведён из финализатора
		protected virtual void Dispose(bool Disposing)
		{
			if (Disposed)
			{
				return;
			}

			if (Disposing)
			{
				/* Освобождаем управляемые ресурсы */

				// Вызов Close() освобождает все управляемые и неуправляемые ресурсы, связанные с сокетом
				// Вызов делает то же, что и Dispose()
				Сокет.Close();
			}

			/* Освобождаем неуправляемые ресурсы */

			Disposed = true;
		}
	}




	/// <summary>
	/// Пользовательская функция-коллбэк, вызываемая для каждого принятого входящего соединения
	/// </summary>
	/// 
	/// <param name="Сокет">Сокет принятого соединения. Пользовательский код забирает этот сокет.</param>
	public delegate void Accept_Completed_Callback(Сокет Сокет);
}
