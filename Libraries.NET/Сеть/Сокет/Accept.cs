using System.Net.Sockets;
using System.Threading.Tasks;

namespace Сеть
{
	public partial class Сокет
	{
		/// <summary>
		/// Принять входящее соединение
		/// </summary>
		public async Task<Сокет> Accept_Async()
		{
			var TaskCompletionSource = new TaskCompletionSource<Сокет>();

			var SocketAsyncEventArgs = Выдать_SocketAsyncEventArgs();

			// Устанавливаем обработчик завершения вызова
			SocketAsyncEventArgs.Completed += Accept_Async_Completed_Event_Handler;

			// Устанавливаем сокет, принимающий соединение - Сокет с таким же протоколом как у этого сокета
			SocketAsyncEventArgs.AcceptSocket = new Сокет(ProtocolType);

			// В UserToken помещаем источник завершения задачи
			SocketAsyncEventArgs.UserToken = TaskCompletionSource;

			// Делаем асинхронный запрос на установление соединения
			bool Asynchronous = AcceptAsync(SocketAsyncEventArgs);

			// Если вызов завершён синхронно, вызываем коллбэк
			if (!Asynchronous)
			{
				Accept_Async_Completed(null, SocketAsyncEventArgs);
			}

			// Ожидаем завершения задачи и возвращаем сокет принятого соединения
			return await TaskCompletionSource.Task;
		}




		// Обработчик завершения вызова AcceptAsync()
		private void Accept_Async_Completed(object Sender, SocketAsyncEventArgs SocketAsyncEventArgs)
		{
			// Источник завершения задачи, связанный с объектом SocketAsyncEventArgs
			var TaskCompletionSource = SocketAsyncEventArgs.UserToken as TaskCompletionSource<Сокет>;

			// Сохраняем нужные нам члены SocketAsyncEventArgs в локальных переменных перед возвратом SocketAsyncEventArgs в пул
			var SocketError = SocketAsyncEventArgs.SocketError;
			var AcceptSocket = SocketAsyncEventArgs.AcceptSocket as Сокет;

			// Удаляем обработчик завершения вызова перед возвратом SocketAsyncEventArgs в общий пул
			SocketAsyncEventArgs.Completed -= Accept_Async_Completed_Event_Handler;

			// Очищаем поле сокета принятого соединения перед возвратом SocketAsyncEventArgs в общий пул
			SocketAsyncEventArgs.AcceptSocket = null;

			// Очищаем поле UserToken перед возвратом SocketAsyncEventArgs в общий пул
			SocketAsyncEventArgs.UserToken = null;

			// Возвращаем SocketAsyncEventArgs в пул - ДО ТОГО как устанавливается результат завершения задачи
			Пул_SocketAsyncEventArgs.Вернуть(SocketAsyncEventArgs);

			// Если операция успешна
			if (SocketError == SocketError.Success)
			{
				// Устанавливаем завершение задачи сокетом принятого соединения
				TaskCompletionSource.SetResult(AcceptSocket);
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
