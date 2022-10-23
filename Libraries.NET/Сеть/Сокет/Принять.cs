using System;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Сеть
{
	public partial class Сокет
	{
		/// <summary>
		/// Получить данные из соединённого (Connected) сокета.
		/// Возвращает количество полученных байт, которое всегда больше нуля (> 0), и меньше или равно Длина (<= Длина).
		/// </summary>
		/// 
		/// <param name="Буфер">Буфер, в который сохранить полученные данные</param>
		/// <param name="Смещение">Смещение в буфере, с которого начинается область для сохранения</param>
		/// <param name="Длина">Длина области для сохранения в байтах</param>
		/// 
		/// <exception cref="SocketException">В случае ошибки, а также корректного или некорректного закрытия соединения</exception>
		public async Task<int> Принять_Async(byte[] Буфер, int Смещение, int Длина)
		{
			var TaskCompletionSource = new TaskCompletionSource<int>();

			var SocketAsyncEventArgs = Выдать_SocketAsyncEventArgs();

			// Устанавливаем обработчик завершения вызова
			SocketAsyncEventArgs.Completed += Обработчик_Завершения_Принять_Async;

			// Устанавливаем буфер
			SocketAsyncEventArgs.SetBuffer(Буфер, Смещение, Длина);

			// В UserToken помещаем источник завершения задачи
			SocketAsyncEventArgs.UserToken = TaskCompletionSource;

			// Делаем асинхронный запрос на получение данных
			bool Asynchronous = ReceiveAsync(SocketAsyncEventArgs);

			// Если вызов завершён синхронно, вызываем коллбэк
			if (!Asynchronous)
			{
				Принять_Async_Завершена(null, SocketAsyncEventArgs);
			}

			// Ожидаем завершения задачи и возвращаем результат
			return await TaskCompletionSource.Task;
		}




		/// <summary>
		/// Получить данные из соединённого (Connected) сокета.
		/// Возвращает количество полученных байт, которое всегда больше нуля (> 0), и меньше или равно Буфер.Length (<= Буфер.Length).
		/// </summary>
		/// 
		/// <param name="Буфер">Буфер, в который сохранить полученные данные</param>
		/// 
		/// <exception cref="SocketException">В случае ошибки, а также корректного или некорректного закрытия соединения</exception>
		public async Task<int> Принять_Async(byte[] Буфер)
		{
			var TaskCompletionSource = new TaskCompletionSource<int>();

			var SocketAsyncEventArgs = Выдать_SocketAsyncEventArgs();

			// Устанавливаем обработчик завершения вызова
			SocketAsyncEventArgs.Completed += Обработчик_Завершения_Принять_Async;

			// Устанавливаем буфер
			SocketAsyncEventArgs.SetBuffer(Буфер, 0, Буфер.Length);

			// В UserToken помещаем источник завершения задачи
			SocketAsyncEventArgs.UserToken = TaskCompletionSource;

			// Делаем асинхронный запрос на получение данных
			bool Asynchronous = ReceiveAsync(SocketAsyncEventArgs);

			// Если вызов завершён синхронно, вызываем коллбэк
			if (!Asynchronous)
			{
				Принять_Async_Завершена(null, SocketAsyncEventArgs);
			}

			// Ожидаем завершения задачи и возвращаем результат
			return await TaskCompletionSource.Task;
		}




		/// <summary>
		/// Получить данные из соединённого (Connected) сокета в течение указанного таймаута.
		/// Возвращает количество полученных байт, которое всегда больше нуля (> 0), и меньше или равно Длина (<= Длина).
		/// В случае таймаута выбрасывает исключение SocketException.
		/// </summary>
		/// 
		/// <param name="Буфер">Буфер, в который сохранить полученные данные</param>
		/// <param name="Смещение">Смещение в буфере, с которого начинается область для сохранения</param>
		/// <param name="Длина">Длина области для сохранения в байтах</param>
		/// 
		/// <param name="Таймаут">
		/// Таймаут в миллисекундах, после которого выбрасывается исключение SocketException - в случае,
		/// если за указанное время данные не были получены.
		/// Может быть Timeout.Infinite.
		/// </param>
		/// 
		/// <exception cref="SocketException">В случае ошибки, корректного или некорректного закрытия соединения, таймаута</exception>
		public async Task<int> Принять_Async(byte[] Буфер, int Смещение, int Длина, int Таймаут)
		{
			var TaskCompletionSource = new TaskCompletionSource<int>();

			var SocketAsyncEventArgs = Выдать_SocketAsyncEventArgs();

			// Устанавливаем обработчик завершения вызова
			SocketAsyncEventArgs.Completed += Обработчик_Завершения_Принять_Async;

			// Устанавливаем буфер
			SocketAsyncEventArgs.SetBuffer(Буфер, Смещение, Длина);

			// В UserToken помещаем источник завершения задачи
			SocketAsyncEventArgs.UserToken = TaskCompletionSource;

			// Делаем асинхронный запрос на получение данных
			bool Asynchronous = ReceiveAsync(SocketAsyncEventArgs);

			// Если вызов завершён синхронно, вызываем коллбэк
			if (!Asynchronous)
			{
				Принять_Async_Завершена(null, SocketAsyncEventArgs);
			}

			// Ожидаем либо завершение задачи получения данных либо завершение задачи таймаута
			var CompletedTask = await Task.WhenAny(TaskCompletionSource.Task, Task.Delay(Таймаут));

			// Если задача получения данных завершилась первой, т.е. данные получены ДО ТОГО, как истёк таймаут
			if (CompletedTask == TaskCompletionSource.Task)
			{
				// Возвращаем результат
				return await TaskCompletionSource.Task;
			}

			/* Таймаут */

			await Task.Factory.StartNew(Позаботиться_О_Заброшенной_Задаче_Task_Int, TaskCompletionSource.Task);

			throw new SocketException((int)SocketError.SocketError);
		}




		/// <summary>
		/// Получить данные из соединённого (Connected) сокета в течение указанного таймаута.
		/// Возвращает количество полученных байт, которое всегда больше нуля (> 0), и меньше или равно Длина (<= Длина).
		/// В случае таймаута выбрасывает исключение SocketException.
		/// </summary>
		/// 
		/// <param name="Буфер">Буфер, в который сохранить полученные данные</param>
		/// 
		/// <param name="Таймаут">
		/// Таймаут в миллисекундах, после которого выбрасывается исключение SocketException - в случае,
		/// если за указанное время данные не были получены.
		/// Может быть Timeout.Infinite.
		/// </param>
		/// 
		/// <exception cref="SocketException">В случае ошибки, корректного или некорректного закрытия соединения, таймаута</exception>
		public async Task<int> Принять_Async(byte[] Буфер, int Таймаут)
		{
			var TaskCompletionSource = new TaskCompletionSource<int>();

			var SocketAsyncEventArgs = Выдать_SocketAsyncEventArgs();

			// Устанавливаем обработчик завершения вызова
			SocketAsyncEventArgs.Completed += Обработчик_Завершения_Принять_Async;

			// Устанавливаем буфер
			SocketAsyncEventArgs.SetBuffer(Буфер, 0, Буфер.Length);

			// В UserToken помещаем источник завершения задачи
			SocketAsyncEventArgs.UserToken = TaskCompletionSource;

			// Делаем асинхронный запрос на получение данных
			bool Asynchronous = ReceiveAsync(SocketAsyncEventArgs);

			// Если вызов завершён синхронно, вызываем коллбэк
			if (!Asynchronous)
			{
				Принять_Async_Завершена(null, SocketAsyncEventArgs);
			}

			// Ожидаем либо завершение задачи получения данных либо завершение задачи таймаута
			var CompletedTask = await Task.WhenAny(TaskCompletionSource.Task, Task.Delay(Таймаут));

			// Если задача получения данных завершилась первой, т.е. данные получены ДО ТОГО, как истёк таймаут
			if (CompletedTask == TaskCompletionSource.Task)
			{
				// Возвращаем результат
				return await TaskCompletionSource.Task;
			}

			/* Таймаут */

			// Поручаем отследить исключения в забрасываемой задаче
			await Task.Factory.StartNew(Позаботиться_О_Заброшенной_Задаче_Task_Int, TaskCompletionSource.Task);

			throw new SocketException((int)SocketError.SocketError);
		}




		private void Принять_Async_Завершена(object Sender, SocketAsyncEventArgs SocketAsyncEventArgs)
		{
			var Источник_Завершения_Задачи = SocketAsyncEventArgs.UserToken as TaskCompletionSource<int>;

			// Сохраняем нужные нам члены SocketAsyncEventArgs в локальных переменных перед возвратом SocketAsyncEventArgs в пул
			var SocketError = SocketAsyncEventArgs.SocketError;
			int Передано_Байт = SocketAsyncEventArgs.BytesTransferred;

			// Очищаем поля перед возвратом SocketAsyncEventArgs в общий пул
			SocketAsyncEventArgs.Completed -= Обработчик_Завершения_Принять_Async;
			SocketAsyncEventArgs.SetBuffer(null, 0, 0);
			SocketAsyncEventArgs.UserToken = null;

			// Возвращаем SocketAsyncEventArgs в пул - ДО ТОГО как устанавливается результат завершения задачи
			// Иначе возобновлённое исполнение может создать второй объект SocketAsyncEventArgs
			// при последующих вызовах ReceiveAsync(), SendAsync() или DisconnectAsync() или других методов
			Пул_SocketAsyncEventArgs.Вернуть(SocketAsyncEventArgs);

			if (SocketError == SocketError.Success)
			{
				// Количество полученных байт больше нуля сигнализирует об успешно полученных данных
				if (Передано_Байт > 0)
				{
					// Возвращаем количество полученных байт
					Источник_Завершения_Задачи.SetResult(Передано_Байт);
				}
				// Нулевое количество полученных байт сигнализирует о корректном закрытии соединения
				else if (Передано_Байт == 0)
				{
					Источник_Завершения_Задачи.SetException(new Корректное_Закрытие_Соединения());
				}
				else
				{
					Источник_Завершения_Задачи.SetException(new ArgumentOutOfRangeException($"Отрицательное Передано_Байт = {Передано_Байт} - вы не должны это видеть"));
				}
			}
			else
			{
				Источник_Завершения_Задачи.SetException(new SocketException((int)SocketError));
			}
		}






		/// <summary>
		/// Позаботиться о заброшенной задаче Task<int>,
		/// в смысле сделать так, чтобы исключение в задаче было отслежено
		/// </summary>
		/// 
		/// <param name="Parameter">Задача Task<int>, о которой нужно позаботиться</param>
		private static async Task Позаботиться_О_Заброшенной_Задаче_Task_Int(object Parameter)
		{
			try
			{
				// Parameter - это задача
				var Task = Parameter as Task<int>;

				// Ожидаем завершения задачи
				await Task;
			}
			// Просто отлавливаем все исключения - чтобы задача завершалась корректно
			catch { }
		}
	}
}
