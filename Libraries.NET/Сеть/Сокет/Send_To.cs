using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Сеть
{
	public partial class Сокет
	{
		/// <summary>
		/// Отправить данные.
		/// Возвращает количество отправленных байт.
		/// </summary>
		/// 
		/// <param name="RemoteEndPoint">Получатель данных</param>
		/// 
		/// <param name="Буфер">Буфер, в котором находицца тело данных</param>
		/// <param name="Смещение">Смещение в буфере, с которого начинаецца тело данных</param>
		/// <param name="Длина">Длина тела данных в байтах</param>
		/// 
		/// <exception cref="SocketException">В случае ошибки</exception>
		public async Task<int> Send_To_Async(IPEndPoint RemoteEndPoint, byte[] Буфер, int Смещение, int Длина)
		{
			// Создаём источник завершения задачи
			var TaskCompletionSource = new TaskCompletionSource<int>();

			var SocketAsyncEventArgs = Выдать_SocketAsyncEventArgs();

			// Устанавливаем обработчик завершения вызова
			SocketAsyncEventArgs.Completed += Send_To_Async_Completed_Event_Handler;

			// Устанавливаем получателя пакета
			SocketAsyncEventArgs.RemoteEndPoint = RemoteEndPoint;

			// Устанавливаем буфер
			SocketAsyncEventArgs.SetBuffer(Буфер, Смещение, Длина);

			// В UserToken помещаем источник завершения задачи
			SocketAsyncEventArgs.UserToken = TaskCompletionSource;

			// Делаем асинхронный запрос на отправку пакета
			bool Asynchronous = SendToAsync(SocketAsyncEventArgs);

			// Если вызов завершён синхронно, вызываем коллбэк
			if (!Asynchronous)
			{
				Send_To_Async_Completed(null, SocketAsyncEventArgs);
			}

			// Ожидаем завершения задачи
			return await TaskCompletionSource.Task;
		}




		/// <summary>
		/// Отправить данные.
		/// Возвращает количество отправленных байт.
		/// </summary>
		/// 
		/// <param name="RemoteEndPoint">Получатель данных</param>
		/// <param name="Data">Отправляемые данные</param>
		/// 
		/// <exception cref="SocketException">В случае ошибки</exception>
		public async Task<int> Send_To_Async(IPEndPoint RemoteEndPoint, byte[] Data)
		{
			var TaskCompletionSource = new TaskCompletionSource<int>();

			var SocketAsyncEventArgs = Выдать_SocketAsyncEventArgs();

			// Устанавливаем обработчик завершения вызова
			SocketAsyncEventArgs.Completed += Send_To_Async_Completed_Event_Handler;

			// Устанавливаем получателя пакета
			SocketAsyncEventArgs.RemoteEndPoint = RemoteEndPoint;

			// Устанавливаем буфер
			SocketAsyncEventArgs.SetBuffer(Data, 0, Data.Length);

			// В UserToken помещаем источник завершения задачи
			SocketAsyncEventArgs.UserToken = TaskCompletionSource;

			// Делаем асинхронный запрос на отправку пакета
			bool Asynchronous = SendToAsync(SocketAsyncEventArgs);

			// Если вызов завершён синхронно, вызываем коллбэк
			if (!Asynchronous)
			{
				Send_To_Async_Completed(null, SocketAsyncEventArgs);
			}

			// Ожидаем завершения задачи
			return await TaskCompletionSource.Task;
		}




		// Обработчик завершения вызова SendToAsync()
		private void Send_To_Async_Completed(object SendToer, SocketAsyncEventArgs SocketAsyncEventArgs)
		{
			// Источник завершения задачи, связанный с объектом SocketAsyncEventArgs
			var TaskCompletionSource = SocketAsyncEventArgs.UserToken as TaskCompletionSource<int>;

			// Сохраняем нужные нам члены SocketAsyncEventArgs в локальных переменных перед возвратом SocketAsyncEventArgs в пул
			var SocketError = SocketAsyncEventArgs.SocketError;
			int BytesTransferred = SocketAsyncEventArgs.BytesTransferred;

			// Удаляем обработчик завершения вызова перед возвратом SocketAsyncEventArgs в общий пул
			SocketAsyncEventArgs.Completed -= Send_To_Async_Completed_Event_Handler;

			// Отвязываем буфер перед возвратом SocketAsyncEventArgs в общий пул
			SocketAsyncEventArgs.SetBuffer(null, 0, 0);

			// Очищаем поле UserToken перед возвратом SocketAsyncEventArgs в общий пул
			SocketAsyncEventArgs.UserToken = null;

			// Возвращаем SocketAsyncEventArgs в пул - ДО ТОГО как устанавливаецца результат завершения задачи
			// Иначе возобновлённое исполнение может создать второй объект SocketAsyncEventArgs при последующем вызове SendToAsync()
			Пул_SocketAsyncEventArgs.Вернуть(SocketAsyncEventArgs);

			// Если операция успешна
			if (SocketError == SocketError.Success)
			{
				// Возвращаем количество отправленных байт
				TaskCompletionSource.SetResult(BytesTransferred);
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
