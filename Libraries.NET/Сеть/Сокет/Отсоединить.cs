using System.Net.Sockets;
using System.Threading.Tasks;

namespace Сеть
{
	public partial class Сокет
	{
		/// <summary>
		/// Отсоединить сокет
		/// </summary>
		/// 
		/// <param name="Использовать_Повторно">Может ли сокет быть повторно использован после закрытия соединения</param>
		public async Task Отсоединить_Async(bool Использовать_Повторно = false)
		{
			// Создаём источник завершения задачи
			// int присутствует потому, что это требует TaskCompletionSource
			var TaskCompletionSource = new TaskCompletionSource<int>();

			var SocketAsyncEventArgs = Выдать_SocketAsyncEventArgs();

			// Устанавливаем обработчик завершения вызова
			SocketAsyncEventArgs.Completed += Обработчик_Завершения_Отсоединить_Async;

			// Устанавливаем флаг, определяющий может ли сокет быть использован повторно
			SocketAsyncEventArgs.DisconnectReuseSocket = Использовать_Повторно;

			// В UserToken помещаем источник завершения задачи
			SocketAsyncEventArgs.UserToken = TaskCompletionSource;

			// Делаем асинхронный запрос на отсоединение
			bool Asynchronous = DisconnectAsync(SocketAsyncEventArgs);

			// Если вызов завершён синхронно, вызываем коллбэк
			if (!Asynchronous)
			{
				Отсоединить_Async_Завершена(null, SocketAsyncEventArgs);
			}

			// Ожидаем завершения задачи
			await TaskCompletionSource.Task;
		}




		// Обработчик завершения вызова DisconnectAsync()
		private void Отсоединить_Async_Завершена(object Sender, SocketAsyncEventArgs SocketAsyncEventArgs)
		{
			// Источник завершения задачи, связанный с объектом SocketAsyncEventArgs
			var TaskCompletionSource = SocketAsyncEventArgs.UserToken as TaskCompletionSource<int>;

			// Сохраняем нужные нам члены SocketAsyncEventArgs в локальных переменных перед возвратом SocketAsyncEventArgs в пул
			var SocketError = SocketAsyncEventArgs.SocketError;

			// Удаляем обработчик завершения вызова перед возвратом SocketAsyncEventArgs в общий пул
			SocketAsyncEventArgs.Completed -= Обработчик_Завершения_Отсоединить_Async;

			// Очищаем поле UserToken перед возвратом SocketAsyncEventArgs в общий пул
			SocketAsyncEventArgs.UserToken = null;

			// Возвращаем SocketAsyncEventArgs в пул - ДО ТОГО как устанавливается результат завершения задачи
			Пул_SocketAsyncEventArgs.Вернуть(SocketAsyncEventArgs);

			// Если операция успешна
			if (SocketError == SocketError.Success)
			{
				// Устанавливаем завершение задачи произвольным значением int
				TaskCompletionSource.SetResult(0);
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
