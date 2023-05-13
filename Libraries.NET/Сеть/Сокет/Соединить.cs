using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Сеть
{
	public partial class Сокет
	{
		/// <summary>
		/// Установить соединение с указанной конечной точкой
		/// </summary>
		/// 
		/// <param name="Конечная_Точка">Конечная точка, с которой нужно установить соединение</param>
		public async Task Соединить_Async(IPEndPoint Конечная_Точка)
		{
			// Создаём источник завершения задачи
			// int присутствует потому, что это требует TaskCompletionSource
			var TaskCompletionSource = new TaskCompletionSource<int>();

			var SocketAsyncEventArgs = Выдать_SocketAsyncEventArgs();

			// Устанавливаем обработчик завершения вызова
			SocketAsyncEventArgs.Completed += Обработчик_Завершения_Соединить_Async;

			// Устанавливаем удалённую конечную точку
			SocketAsyncEventArgs.RemoteEndPoint = Конечная_Точка;

			// В UserToken помещаем источник завершения задачи
			SocketAsyncEventArgs.UserToken = TaskCompletionSource;

			// Делаем асинхронный запрос на установление соединения
			bool Asynchronous = ConnectAsync(SocketAsyncEventArgs);

			// Если вызов завершён синхронно, вызываем коллбэк
			if (!Asynchronous)
			{
				Соединить_Async_Завершена(null, SocketAsyncEventArgs);
			}

			// Ожидаем завершения задачи
			await TaskCompletionSource.Task;
		}




		/// <summary>
		/// Установить соединение с удалённым адресом и портом
		/// </summary>
		/// 
		/// <param name="Адрес">Адрес, с которым нужно установить соединение</param>
		/// <param name="Порт">Порт, с которым нужно установить соединение</param>
		public async Task Соединить_Async(IPAddress Адрес, UInt16 Порт)
		{
			var Конечная_Точка = new IPEndPoint(Адрес, Порт);

			await Соединить_Async(Конечная_Точка);
		}




		// Обработчик завершения вызова ConnectAsync()
		private void Соединить_Async_Завершена(object Sender, SocketAsyncEventArgs SocketAsyncEventArgs)
		{
			// Источник завершения задачи, связанный с объектом SocketAsyncEventArgs
			var TaskCompletionSource = SocketAsyncEventArgs.UserToken as TaskCompletionSource<int>;

			// Сохраняем нужные нам члены SocketAsyncEventArgs в локальных переменных перед возвратом SocketAsyncEventArgs в пул
			var SocketError = SocketAsyncEventArgs.SocketError;

			// Удаляем обработчик завершения вызова перед возвратом SocketAsyncEventArgs в общий пул
			SocketAsyncEventArgs.Completed -= Обработчик_Завершения_Соединить_Async;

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
