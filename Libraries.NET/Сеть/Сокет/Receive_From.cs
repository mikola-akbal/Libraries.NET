using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Сеть
{
	public partial class Сокет
	{
		/// <summary>
		/// Получить данные из сокета от указанной удалённой конечной точки.
		/// Возвращает SocketReceiveFromResult c количеством полученных байт и удалённой точкой, от которой получены данные.
		/// </summary>
		/// 
		/// <param name="RemoteEndPoint">
		/// Удалённая точка, от которой требуется получить данные.
		/// Если равно null, получает данные от любой удалённой точки.
		/// </param>
		/// 
		/// <param name="Буфер">Буфер, в который сохранить полученные данные</param>
		/// <param name="Смещение">Смещение в буфере, с которого начинается область для сохранения</param>
		/// <param name="Длина">Длина области для сохранения в байтах</param>
		/// 
		/// <exception cref="SocketException">В случае ошибки</exception>
		public async Task<SocketReceiveFromResult> Receive_From_Async(IPEndPoint RemoteEndPoint, byte[] Буфер, int Смещение, int Длина)
		{
			var TaskCompletionSource = new TaskCompletionSource<SocketReceiveFromResult>();

			var SocketAsyncEventArgs = Выдать_SocketAsyncEventArgs();

			// Устанавливаем обработчик завершения вызова
			SocketAsyncEventArgs.Completed += Receive_From_Async_Completed_Event_Handler;

			// Устанавливаем удалённую конечную точку
			if (RemoteEndPoint != null)
			{
				SocketAsyncEventArgs.RemoteEndPoint = RemoteEndPoint;
			}
			// RemoteEndPoint == null - получить данные от ЛЮБОЙ удалённой точки
			else
			{
				if (AddressFamily == AddressFamily.InterNetwork)
				{
					SocketAsyncEventArgs.RemoteEndPoint = Любой.IPv4.Конечная_Точка;
				}
				// InterNetworkV6
				else
				{
					SocketAsyncEventArgs.RemoteEndPoint = Любой.IPv6.Конечная_Точка;
				}
			}

			// Устанавливаем буфер
			SocketAsyncEventArgs.SetBuffer(Буфер, Смещение, Длина);

			// В UserToken помещаем источник завершения задачи
			SocketAsyncEventArgs.UserToken = TaskCompletionSource;

			// Делаем асинхронный запрос на получение данных
			bool Asynchronous = ReceiveFromAsync(SocketAsyncEventArgs);

			// Если вызов завершён синхронно, вызываем коллбэк
			if (!Asynchronous)
			{
				Receive_From_Async_Completed(null, SocketAsyncEventArgs);
			}

			// Ожидаем завершения задачи и возвращаем результат
			return await TaskCompletionSource.Task;
		}




		/// <summary>
		/// Получить данные из сокета от любой удалённой точки.
		/// Возвращает SocketReceiveFromResult c количеством полученных байт и удалённой точкой, от которой получены данные.
		/// </summary>
		/// 
		/// <param name="Буфер">Буфер, в который сохранить полученные данные</param>
		/// <param name="Смещение">Смещение в буфере, с которого начинается область для сохранения</param>
		/// <param name="Длина">Длина области для сохранения в байтах</param>
		/// 
		/// <exception cref="SocketException">В случае ошибки</exception>
		public async Task<SocketReceiveFromResult> Receive_From_Async(byte[] Буфер, int Смещение, int Длина)
		{
			var TaskCompletionSource = new TaskCompletionSource<SocketReceiveFromResult>();

			var SocketAsyncEventArgs = Выдать_SocketAsyncEventArgs();

			// Устанавливаем обработчик завершения вызова
			SocketAsyncEventArgs.Completed += Receive_From_Async_Completed_Event_Handler;

			// Устанавливаем удалённую конечную точку
			if (AddressFamily == AddressFamily.InterNetwork)
			{
				SocketAsyncEventArgs.RemoteEndPoint = Любой.IPv4.Конечная_Точка;
			}
			// InterNetworkV6
			else
			{
				SocketAsyncEventArgs.RemoteEndPoint = Любой.IPv6.Конечная_Точка;
			}

			// Устанавливаем буфер
			SocketAsyncEventArgs.SetBuffer(Буфер, Смещение, Длина);

			// В UserToken помещаем источник завершения задачи
			SocketAsyncEventArgs.UserToken = TaskCompletionSource;

			// Делаем асинхронный запрос на получение данных
			bool Asynchronous = ReceiveFromAsync(SocketAsyncEventArgs);

			// Если вызов завершён синхронно, вызываем коллбэк
			if (!Asynchronous)
			{
				Receive_From_Async_Completed(null, SocketAsyncEventArgs);
			}

			// Ожидаем завершения задачи и возвращаем результат
			return await TaskCompletionSource.Task;
		}




		/// <summary>
		/// Получить данные из сокета от указанной удалённой конечной точки.
		/// Возвращает SocketReceiveFromResult c количеством полученных байт и удалённой точкой, от которой получены данные.
		/// </summary>
		/// 
		/// <param name="RemoteEndPoint">
		/// Удалённая точка, от которой требуется получить данные.
		/// Если равно null, получает данные от любой удалённой точки.
		/// </param>
		/// 
		/// <param name="Буфер">Буфер, в который сохранить полученные данные</param>
		/// 
		/// <exception cref="SocketException">В случае ошибки</exception>
		public async Task<SocketReceiveFromResult> Receive_From_Async(IPEndPoint RemoteEndPoint, byte[] Буфер)
		{
			var TaskCompletionSource = new TaskCompletionSource<SocketReceiveFromResult>();

			var SocketAsyncEventArgs = Выдать_SocketAsyncEventArgs();

			// Устанавливаем обработчик завершения вызова
			SocketAsyncEventArgs.Completed += Receive_From_Async_Completed_Event_Handler;

			// Устанавливаем удалённую конечную точку
			if (RemoteEndPoint != null)
			{
				SocketAsyncEventArgs.RemoteEndPoint = RemoteEndPoint;
			}
			// RemoteEndPoint == null - получить данные от ЛЮБОЙ удалённой точки
			else
			{
				if (AddressFamily == AddressFamily.InterNetwork)
				{
					SocketAsyncEventArgs.RemoteEndPoint = Любой.IPv4.Конечная_Точка;
				}
				// InterNetworkV6
				else
				{
					SocketAsyncEventArgs.RemoteEndPoint = Любой.IPv6.Конечная_Точка;
				}
			}

			// Устанавливаем буфер
			SocketAsyncEventArgs.SetBuffer(Буфер, 0, Буфер.Length);

			// В UserToken помещаем источник завершения задачи
			SocketAsyncEventArgs.UserToken = TaskCompletionSource;

			// Делаем асинхронный запрос на получение данных
			bool Asynchronous = ReceiveFromAsync(SocketAsyncEventArgs);

			// Если вызов завершён синхронно, вызываем коллбэк
			if (!Asynchronous)
			{
				Receive_From_Async_Completed(null, SocketAsyncEventArgs);
			}

			// Ожидаем завершения задачи и возвращаем результат
			return await TaskCompletionSource.Task;
		}




		/// <summary>
		/// Получить данные из сокета от любой удалённой точки.
		/// Возвращает SocketReceiveFromResult c количеством полученных байт и удалённой точкой, от которой получены данные.
		/// </summary>
		/// 
		/// <param name="Буфер">Буфер, в который сохранить полученные данные</param>
		/// 
		/// <exception cref="SocketException">В случае ошибки</exception>
		public async Task<SocketReceiveFromResult> Receive_From_Async(byte[] Буфер)
		{
			var TaskCompletionSource = new TaskCompletionSource<SocketReceiveFromResult>();

			var SocketAsyncEventArgs = Выдать_SocketAsyncEventArgs();

			// Устанавливаем обработчик завершения вызова
			SocketAsyncEventArgs.Completed += Receive_From_Async_Completed_Event_Handler;

			// Устанавливаем удалённую конечную точку
			if (AddressFamily == AddressFamily.InterNetwork)
			{
				SocketAsyncEventArgs.RemoteEndPoint = Любой.IPv4.Конечная_Точка;
			}
			// InterNetworkV6
			else
			{
				SocketAsyncEventArgs.RemoteEndPoint = Любой.IPv6.Конечная_Точка;
			}

			// Устанавливаем буфер
			SocketAsyncEventArgs.SetBuffer(Буфер, 0, Буфер.Length);

			// В UserToken помещаем источник завершения задачи
			SocketAsyncEventArgs.UserToken = TaskCompletionSource;

			// Делаем асинхронный запрос на получение данных
			bool Asynchronous = ReceiveFromAsync(SocketAsyncEventArgs);

			// Если вызов завершён синхронно, вызываем коллбэк
			if (!Asynchronous)
			{
				Receive_From_Async_Completed(null, SocketAsyncEventArgs);
			}

			// Ожидаем завершения задачи и возвращаем результат
			return await TaskCompletionSource.Task;
		}




		// Обработчик завершения вызова ReceiveFromAsync()
		private void Receive_From_Async_Completed(object Sender, SocketAsyncEventArgs SocketAsyncEventArgs)
		{
			// Источник завершения задачи, связанный с объектом SocketAsyncEventArgs
			var TaskCompletionSource = SocketAsyncEventArgs.UserToken as TaskCompletionSource<SocketReceiveFromResult>;

			// Сохраняем нужные нам члены SocketAsyncEventArgs в локальных переменных перед возвратом SocketAsyncEventArgs в пул
			var SocketError = SocketAsyncEventArgs.SocketError;
			int BytesTransferred = SocketAsyncEventArgs.BytesTransferred;
			var RemoteEndPoint = SocketAsyncEventArgs.RemoteEndPoint;

			// Удаляем обработчик завершения вызова перед возвратом SocketAsyncEventArgs в общий пул
			SocketAsyncEventArgs.Completed -= Receive_From_Async_Completed_Event_Handler;

			// Отвязываем буфер перед возвратом SocketAsyncEventArgs в общий пул
			SocketAsyncEventArgs.SetBuffer(null, 0, 0);

			// Сбрасываем RemoteEndPoint перед возвратом SocketAsyncEventArgs в общий пул
			SocketAsyncEventArgs.RemoteEndPoint = null;

			// Очищаем поле UserToken перед возвратом SocketAsyncEventArgs в общий пул
			SocketAsyncEventArgs.UserToken = null;

			// Возвращаем SocketAsyncEventArgs в пул - ДО ТОГО как устанавливается результат завершения задачи
			// Иначе возобновлённое исполнение может создать второй объект SocketAsyncEventArgs
			// при последующих вызовах ReceiveFromAsync(), SendToAsync() или DisconnectAsync() или других методов
			Пул_SocketAsyncEventArgs.Вернуть(SocketAsyncEventArgs);

			// Если операция успешна
			if (SocketError == SocketError.Success)
			{
				// Создаём результат завершения операции
				var SocketReceiveFromResult = new SocketReceiveFromResult();

				// Устанавливаем его свойства
				SocketReceiveFromResult.ReceivedBytes = BytesTransferred;
				SocketReceiveFromResult.RemoteEndPoint = RemoteEndPoint;

				// Завершаем асинхронную задачу этим объектом
				TaskCompletionSource.SetResult(SocketReceiveFromResult);
			}
			// Если возникла ошибка
			else
			{
				// Возвращаем исключение
				TaskCompletionSource.SetException(new SocketException((int)SocketError));
			}
		}
	}
}
