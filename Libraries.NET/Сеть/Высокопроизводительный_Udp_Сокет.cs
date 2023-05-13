using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Потоки;

namespace Сеть
{
	/// <summary>
	/// Высокопроизводительный UDP сокет
	/// </summary>
	/// 
	/// <remarks>
	/// Высокопроизводительный Дуал-Стековый (Dual-Stack) UDP Сокет
	/// </remarks>
	public class Высокопроизводительный_Udp_Сокет : IDisposable
	{
		// Сокет, являющийся скудным ресурсом - пространство портов очень небольшое
		private readonly Сокет Сокет;

		// Размер буфера для отправляемых данных в байтах
		private readonly int SendBufferLength;

		// Размер буфера для получаемых данных в байтах
		private readonly int ReceiveBufferLength;

		// Пул SocketAsyncEventArgs, используемых в операциях отправки
		private readonly Конкурентный_Пул<SocketAsyncEventArgs> SendToPool;




		/// <summary>
		/// Конструктор
		/// </summary>
		/// 
		/// <param name="SendBufferLength">Размер буфера для отправки данных в байтах.
		/// Все <c>SocketAsyncEventArgs</c> в пуле <c>SendToPool</c>, предназначенном для отправки пакетов,
		/// имеют этот размер буфера. Т.е.длина пакетов, отправляемых с помощью <c>SendTo()</c>
		/// не может превышать этот размер - иначе возникнет исключение.</param>
		/// 
		/// <param name="ReceiveBufferLength">Размер буфера для принимаемых пакетов в байтах.
		/// Все <c>SocketAsyncEventArgs</c>, используемые в вызовах <c>ReceiveFromAsync()</c>,
		/// имеют этот размер буфера. Если приходит пакет с бОльшей длиной,
		/// SocketError устанавливается в MessageSize, и вызов пользовательского коллбэка
		/// не происходит.</param>
		public Высокопроизводительный_Udp_Сокет(int SendBufferLength, int ReceiveBufferLength)
		{
			Сокет = new Сокет(ProtocolType.Udp);

			this.SendBufferLength = SendBufferLength;
			this.ReceiveBufferLength = ReceiveBufferLength;

			SendToPool = new Конкурентный_Пул<SocketAsyncEventArgs>();
		}




		/// <summary>
		/// Привязывает сокет к указанной локальной точке
		/// </summary>
		public void Привязать(IPEndPoint LocalEndPoint)
		{
			Сокет.Bind(LocalEndPoint);
		}




		/// <summary>
		/// Привязывает сокет к произвольной локальной точке
		/// </summary>
		public void Привязать()
		{
			Сокет.Привязать();
		}




		/// <summary>
		/// Возвращает размер пула SendTo
		/// </summary>
		/// 
		/// <remarks>
		/// Позволяет судить об интенсивности отправки и желательности увеличения начального размера пула
		/// </remarks>
		public int КоличествоВПулеSendTo
		{
			get
			{
				return SendToPool.Количество;
			}
		}




		/* Текущее количество асинхронных запросов на получение пакета
		 * 
		 * После вызова ReceiveFromAsync() значение этого поля увеличиваееца на единицу
		 * При вызове коллбэка ReceiveFromCompleted() значение поля уменьшается на единицу
		 * 
		 * Т.е. это поле показывает какое количество асинхронных запросов в данный момент времени
		 * находится в сокете в ожидании следующего пакета
		 * 
		 * Это поле является пробником, позволяющим судить о необходимости увеличения
		 * числа параллельных асинхронных запросов, когда количество пакетов растёт
		 * 
		 * Чтобы не быть узким местом, это число никогда не должно снижаться до нуля
		*/
		private int CurrentReceiveFromRequestCount = 0;




		/* Счётчик, в котором фиксируются случаи,
		 * когда количество асинхронных запросов на получение пакета достигло нуля
		 * 
		 * Позволяет судить о необходимости увеличения количества параллельных запросов
		*/
		private Int64 ReceiveFromRequestCountBecameZeroField = 0;

		/// <summary>
		/// Возвращает число случаев, когда количество асинхронных запросов на получение пакета достигло нуля
		/// </summary>
		/// 
		/// <remarks>
		/// Позволяет судить о необходимости увеличения количества параллельных запросов
		/// </remarks>
		public Int64 ReceiveFromRequestCountBecameZero
		{
			get
			{
				return ReceiveFromRequestCountBecameZeroField;
			}
		}




		/* Минимальное количество асинхронных запросов на получение пакета,
		 * зафиксированное за всё время работы с текущим экземпляром
		*/
		private int MinimalReceiveFromRequestCountField = int.MaxValue;

		/// <summary>
		/// Возвращает минимальное количество асинхронных запросов на получение пакета,
		/// зафиксированное за всё время работы с текущим экземпляром
		/// </summary>
		public int MinimalReceiveFromRequestCount
		{
			get
			{
				return MinimalReceiveFromRequestCountField;
			}
		}




		// Пользовательская функция-коллбэк, вызываемая для каждого полученного пакета
		private ReceiveFromCompletedCallback ReceiveFromCompletedCallback;

		/// <summary>
		/// Начинает получение пакетов на привязанном (Bound) сокете.
		/// Использует ReceiveFromRequestCount асинхронных запросов на получение.
		/// </summary>
		/// 
		/// <param name="ReceiveFromRequestCount">
		/// Количество параллельных асинхронных запросов на получение.
		/// Чем выше загруженность Сервера - тем большее число запросов требуется.
		/// Смотри MinimalReceiveFromRequestCount, ReceiveFromRequestCountBecameZero.
		/// </param>
		/// 
		/// <param name="ReceiveFromCompletedCallback">Пользовательская функция-коллбэк, вызываемая для каждого полученного пакета</param>
		/// <param name="UserToken">Произвольный пользовательский объект, который будет передаваться в коллбэк в параметре UserToken</param>
		public void StartReceiveFrom(int ReceiveFromRequestCount, ReceiveFromCompletedCallback ReceiveFromCompletedCallback, object UserToken = null)
		{
			this.ReceiveFromCompletedCallback = ReceiveFromCompletedCallback;

			for (int Индекс = 0; Индекс < ReceiveFromRequestCount; Индекс++)
			{
				// Создаём объект асинхронной сокетной операции
				var SocketAsyncEventArgs = new SocketAsyncEventArgs();

				// Устанавливаем обработчик завершения асинхронной операции
				SocketAsyncEventArgs.Completed += new EventHandler<SocketAsyncEventArgs>(ReceiveFromCompleted);

				// Создаём буфер
				byte[] Буфер = new byte[ReceiveBufferLength];

				// Устанавливаем буфер
				SocketAsyncEventArgs.SetBuffer(Буфер, 0, ReceiveBufferLength);

				// Устанавливаем пользовательский объект
				SocketAsyncEventArgs.UserToken = UserToken;

				// Устанавливаем приём данных от любой удалённой конечной точки
				if (Сокет.AddressFamily == AddressFamily.InterNetwork)
				{
					SocketAsyncEventArgs.RemoteEndPoint = Любой.IPv4.Конечная_Точка;
				}
				// InterNetworkV6
				else
				{
					SocketAsyncEventArgs.RemoteEndPoint = Любой.IPv6.Конечная_Точка;
				}

				bool Asynchronous = Сокет.ReceiveFromAsync(SocketAsyncEventArgs);

				System.Threading.Interlocked.Increment(ref CurrentReceiveFromRequestCount);

				if (!Asynchronous)
				{
					/* Чтобы не задерживать возврат из StartReceiveFrom(),
					 * обработку синхронно полученных пакетов поручаем пулу потоков
					 * 
					 * Рекурсивные вызовы метода ReceiveCompleted() могут задержать возврат из StartReceiveFrom(),
					 * и помешать запуску Сервера,
					 * могут задержать вызов очередного ReceiveFromAsync(), и замедлить запуск
					*/
					ThreadPool.QueueUserWorkItem(ReceiveFromCompletedStartTask, SocketAsyncEventArgs);
				}
			}
		}




		/// <summary>
		/// Начинает получение пакетов на привязанном (Bound) сокете.
		/// Использует один асинхронный запрос на получение.
		/// </summary>
		/// 
		/// <param name="ReceiveFromCompletedCallback">Пользовательская функция-коллбэк, вызываемая для каждого полученного пакета</param>
		/// <param name="UserToken">Произвольный пользовательский объект, который будет передаваться в коллбэк в параметре UserToken</param>
		public void StartReceiveFrom(ReceiveFromCompletedCallback ReceiveFromCompletedCallback, object UserToken = null)
		{
			StartReceiveFrom(1, ReceiveFromCompletedCallback, UserToken);
		}




		// Метод задачи, запускаемой только из StartReceiveFrom() для избежания рекурсивных вызовов ReceiveFromCompleted()
		private void ReceiveFromCompletedStartTask(object Parameter)
		{
			try
			{
				var SocketAsyncEventArgs = Parameter as SocketAsyncEventArgs;
				ReceiveFromCompleted(null, SocketAsyncEventArgs);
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
		 * bool Asynchronous = Socket.ReceiveFromAsync(SocketAsyncEventArgs);
		 * 
		 * но с отлавливанием исключения SocketException в цикле
		 * 
		 * В случае возникновения исключения SocketException,
		 * метод делает вызов Socket.ReceiveFromAsync() снова и снова
		 * Через определённое число попыток начинает делать паузу между попытками
		 * 
		 * Предназначен для вызова из ReceiveFromCompleted() во избежание нежелательных эффектов этого исключения в этом методе
		 * В ReceiveFromCompleted() в случае этого исключения делать возврат нежелательно, поскольку исключение может возникнуть
		 * в процессе работы, и это уменьшит количество параллельных запросов на приём пакетов
		 * Пропускать это исключение на обработку выше по стеку тоже нежелательно, поскольку ReceiveFromCompleted() - это коллбэк
		 * и вышележащего кода просто нет: SocketException, не обработанное здесь, приведёт к завершению процесса
		 * 
		 * Поэтому выбран метод циклического вызова, в надежде, что ошибка исчезнет
		 * В случае закрытия сокета этот цикл прекратится по причине выбрасывания ObjectDisposedException
		 * 
		 * Использовать асинхронный метод и асинхронную задержку Task.Delay() не получается по той причине,
		 * что создания Task будут вносить постоянные задержки в работу коллбэка
		 * Поэтому, используются Thread.Yield() и Thread.Sleep()
		 * На деле это может привести к тому, что какой-то или какие-то (вплоть до числа параллельных запросов на получение)
		 * из потоков, принадлежащих пулу потоков, могут оказаться занятыми только одной задачей вращения в этом цикле
		 * Но. За всё время тестирования не было выявлено ни единого исключения SocketException, что говорит о том,
		 * происходит это нечасто. А максимальное число потоков в пуле потоков велико - больше 32 тысяч, и они создаются
		 * динамически в случае нехватки. Т.е. если какой-то из потоков окажется занят этим циклом, его нехватка будет
		 * компенсирована созданием нового потока автоматически.
		*/
		private bool ReceiveFromAsyncCatchSocketExceptionCycle(SocketAsyncEventArgs SocketAsyncEventArgs)
		{
			// Счётчик числа итераций
			UInt64 Counter = 0;

			while (true)
			{
				bool Asynchronous;
				try
				{
					// Делаем вызов ReceiveFromAsync()
					Asynchronous = Сокет.ReceiveFromAsync(SocketAsyncEventArgs);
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
						Thread.Sleep(1); /* ms */
					}
					// Следующая фаза попыток - перед повторением поток засыпает на среднее время
					else if (Counter < 10000)
					{
						Thread.Sleep(10); /* ms */
					}
					// Всё остальное время - перед повторением поток засыпает на долгое время
					else
					{
						Thread.Sleep(100); /* ms */
					}

					Counter++;
					continue;
				}

				return Asynchronous;
			}
		}




		// Метод, вызываемый при завершении асинхронной операции получения пакета
		private void ReceiveFromCompleted(object Sender, SocketAsyncEventArgs SocketAsyncEventArgs)
		{
			/* Если операция приёма была отменена вследствие закрытия сокета, возвращаем управление
			 * 
			 * SocketError.OperationAborted - 995 - The overlapped operation was aborted due to the closure of the Socket
			*/
			if (SocketAsyncEventArgs.SocketError == SocketError.OperationAborted)
			{
				return;
			}

			// Уменьшаем счётчик вызовов ReceiveFromAsync()
			int DecrementedValue = System.Threading.Interlocked.Decrement(ref CurrentReceiveFromRequestCount);

			/* Если счётчик вызовов ReceiveFromAsync() достиг нуля,
			 * увеличиваем счётчик достижений нуля
			*/
			if (DecrementedValue <= 0)
			{
				System.Threading.Interlocked.Increment(ref ReceiveFromRequestCountBecameZeroField);
			}

			// Если счётчик меньше минимального, сохраняем значение как минимальное
			Потоки.Interlocked.CompareExchangeGreater(ref MinimalReceiveFromRequestCountField, DecrementedValue, DecrementedValue);

			// Если пакет успешно получен, вызываем пользовательский коллбэк
			if (SocketAsyncEventArgs.SocketError == SocketError.Success)
			{
				ReceiveFromCompletedCallback(SocketAsyncEventArgs.RemoteEndPoint as IPEndPoint, SocketAsyncEventArgs.Buffer, SocketAsyncEventArgs.Offset, SocketAsyncEventArgs.BytesTransferred, SocketAsyncEventArgs.UserToken);
			}

			// Устанавливаем приём данных от любой удалённой конечной точки
			if (Сокет.AddressFamily == AddressFamily.InterNetwork)
			{
				SocketAsyncEventArgs.RemoteEndPoint = Любой.IPv4.Конечная_Точка;
			}
			// InterNetworkV6
			else
			{
				SocketAsyncEventArgs.RemoteEndPoint = Любой.IPv6.Конечная_Точка;
			}

			bool Asynchronous;
			try
			{
				/* Делаем новый вызов ReceiveFromAsync(), используя тот же объект SocketAsyncEventArgs
				 * Делаем в цикле, отлавливая SocketException
				*/
				Asynchronous = ReceiveFromAsyncCatchSocketExceptionCycle(SocketAsyncEventArgs);
			}
			/* Отлавливаем случаи, когда уже вызван Dispose()
			 * Сокет уже закрыт - просто возвращаем управление
			*/
			catch (ObjectDisposedException)
			{
				return;
			}

			// Увеличиваем счётчик вызовов ReceiveFromAsync()
			System.Threading.Interlocked.Increment(ref CurrentReceiveFromRequestCount);

			// Если вызов завершён синхронно, вызываем этот же коллбэк рекурсивно
			if (!Asynchronous)
			{
				ReceiveFromCompleted(null, SocketAsyncEventArgs);
			}
		}




		// Создаёт SocketAsyncEventArgs для операции отправки
		private SocketAsyncEventArgs CreateSendToSocketAsyncEventArgs()
		{
			var SocketAsyncEventArgs = new SocketAsyncEventArgs();

			SocketAsyncEventArgs.Completed += new EventHandler<SocketAsyncEventArgs>(SendToCompleted);

			byte[] Буфер = new byte[SendBufferLength];

			SocketAsyncEventArgs.SetBuffer(Буфер, 0, SendBufferLength);

			return SocketAsyncEventArgs;
		}




		/// <summary>
		/// Отправляет пакет
		/// </summary>
		/// 
		/// <param name="RemoteEndPoint">Куда отправляется пакет</param>
		/// 
		/// <param name="Буфер">Буфер, содержащий тело пакета</param>
		/// <param name="Смещение">Смещение в буфере, с которого начинается тело пакета</param>
		/// <param name="Длина">Длина тела пакета в байтах</param>
		/// 
		/// <exception cref="ArgumentOutOfRangeException">Возникает в случае, если длина отправляемого пакета больше,
		/// чем длина буфера отправки <c>SendBufferLength</c></exception>
		public void SendTo(IPEndPoint RemoteEndPoint, byte[] Буфер, int Смещение, int Длина)
		{
			/* Берём из пула объект асинхронной сокетной операции
			 * Если пул пустой - создаём
			*/
			SocketAsyncEventArgs SocketAsyncEventArgs;
			if (!SendToPool.Выдать(out SocketAsyncEventArgs))
			{
				SocketAsyncEventArgs = CreateSendToSocketAsyncEventArgs();
			}

			// Устанавливаем назначение пакета
			SocketAsyncEventArgs.RemoteEndPoint = RemoteEndPoint;

			if (Длина > SendBufferLength)
			{
				throw new ArgumentOutOfRangeException($"Длина отправляемых данных ({Длина}) больше, чем длина буфера отправки SendBufferLength ({SendBufferLength})");
			}

			// Устанавливаем границу отправляемых данных
			SocketAsyncEventArgs.SetBuffer(SocketAsyncEventArgs.Offset, Длина);

			// Копируем тело пакета в буфер SocketAsyncEventArgs
			Array.Copy(Буфер, Смещение, SocketAsyncEventArgs.Buffer, SocketAsyncEventArgs.Offset, Длина);

			bool Asynchronous;
			try
			{
				// Отправляем пакет
				Asynchronous = Сокет.SendToAsync(SocketAsyncEventArgs);
			}
			// В случае любого SocketException просто считаем, что отправка не удалась
			catch (SocketException)
			{
				return;
			}
			/* Отлавливаем случаи, когда уже вызван Dispose()
			 * Сокет уже закрыт - просто возвращаем управление без отправки
			*/
			catch (ObjectDisposedException)
			{
				return;
			}

			// Если вызов завершён синхронно, вызываем коллбэк в этом же потоке
			if (!Asynchronous)
			{
				SendToCompleted(null, SocketAsyncEventArgs);
			}
		}




		/// <summary>
		/// Отправляет пакет
		/// </summary>
		/// 
		/// <param name="RemoteEndPoint">Куда отправляется пакет</param>
		/// <param name="Тело_Пакета">Тело пакета</param>
		/// 
		/// <exception cref="ArgumentOutOfRangeException">Возникает в случае, если длина отправляемого пакета больше,
		/// чем длина буфера отправки <c>SendBufferLength</c></exception>
		public void SendTo(IPEndPoint RemoteEndPoint, byte[] Тело_Пакета)
		{
			SendTo(RemoteEndPoint, Тело_Пакета, 0, Тело_Пакета.Length);
		}




		/* Метод, вызываемый при завершении асинхронной операции отправки пакета
		*/
		private void SendToCompleted(object Sender, SocketAsyncEventArgs SocketAsyncEventArgs)
		{
			/* Если операция отправки была отменена вследствие закрытия сокета, возвращаем управление
			 * 
			 * SocketError.OperationAborted - 995 - The overlapped operation was aborted due to the closure of the Socket
			 * 
			 * При тестировании увидеть вызов этого коллбэка с этим кодом ошибки не удалось,
			 * в отличие от ReceiveFromCompleted(), где его видно явно
			 * 
			 * Оставляем - возможно, это произойдёт при более интенсивной нагрузке,
			 * в этом случае отсутствие возвращений SocketAsyncEventArgs в пул ускорит закрытие Сервера
			*/
			if (SocketAsyncEventArgs.SocketError == SocketError.OperationAborted)
			{
				return;
			}

			// Возвращаем SocketAsyncEventArgs в пул
			SendToPool.Вернуть(SocketAsyncEventArgs);
		}




		/// <summary>
		/// Закрывает сокет
		/// </summary>
		public void Close()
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
	/// Пользовательская функция-коллбэк, вызываемая для каждого полученного пакета
	/// </summary>
	/// 
	/// <param name="RemoteEndPoint">Удалённая точка, от которой получен пакет</param>
	/// <param name="Буфер">Буфер, в котором находится тело пакета</param>
	/// <param name="Смещение">Смещение в буфере, с которого начинается тело пакета</param>
	/// <param name="Длина">Длина тела пакета в байтах</param>
	/// <param name="UserToken">Произвольный пользовательский объект, переданный в StartReceiveFrom()</param>
	public delegate void ReceiveFromCompletedCallback(IPEndPoint RemoteEndPoint, byte[] Буфер, int Смещение, int Длина, object UserToken);
}
