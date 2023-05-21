using System;
using System.Net;
using System.Net.Sockets;
using Потоки;

namespace Сеть
{
	/// <summary>
	/// Сокет
	/// </summary>
	/// 
	/// <remarks>
	/// Дуал-Стековый (Dual-Stack) Сокет.
	/// 
	/// Расширяет класс Socket. Добавлены асинхронные методы C# (async/await).
	/// </remarks>
	public partial class Сокет : Socket
	{
		private readonly EventHandler<SocketAsyncEventArgs> Обработчик_Завершения_Соединить_Async;

		private readonly EventHandler<SocketAsyncEventArgs> Обработчик_Завершения_Отсоединить_Async;

		private readonly EventHandler<SocketAsyncEventArgs> Accept_Async_Completed_Event_Handler;

		private readonly EventHandler<SocketAsyncEventArgs> Обработчик_Завершения_Отправить_Async;

		private readonly EventHandler<SocketAsyncEventArgs> Обработчик_Завершения_Принять_Async;

		private readonly EventHandler<SocketAsyncEventArgs> Send_To_Async_Completed_Event_Handler;

		private readonly EventHandler<SocketAsyncEventArgs> Receive_From_Async_Completed_Event_Handler;




		/// <summary>
		/// Создаёт Сокет
		/// </summary>
		/// 
		/// <param name="Тип_Протокола">Протокол сокета - только Tcp или Udp</param>
		public Сокет(ProtocolType Тип_Протокола) : base(

															/********* AddressFamily - семейство адресов *********/

															// Dual-Stack - это IPv6, использующий отображение IPv4 на IPv6
															AddressFamily.InterNetworkV6,

															/********* SocketType - тип сокета, зависит от протокола *********/

															// Если это TCP или UDP - корректные параметры
															(Тип_Протокола == ProtocolType.Tcp || Тип_Протокола == ProtocolType.Udp)
															?(
																// То берём соответствующий протоколу тип сокета
																(Тип_Протокола == ProtocolType.Tcp) ? SocketType.Stream : SocketType.Dgram
															):
															// Иначе - некорректный параметр
															throw new ArgumentException($"Некорректный параметр Тип_Протокола = {Тип_Протокола}")
															,

															/********* ProtocolType - тип протокола *********/

															// Если это TCP или UDP - корректные параметры
															(Тип_Протокола == ProtocolType.Tcp || Тип_Протокола == ProtocolType.Udp)
															?
																// То передаём этот параметр
																Тип_Протокола
															:
															// Иначе - некорректный параметр
															throw new ArgumentException($"Некорректный параметр Тип_Протокола = {Тип_Протокола}")
														)
		{
			// Включаем режим Дуал-Стек (Dual-Stack)
			DualMode = true;

			Обработчик_Завершения_Соединить_Async = new EventHandler<SocketAsyncEventArgs>(Соединить_Async_Завершена);

			Обработчик_Завершения_Отсоединить_Async = new EventHandler<SocketAsyncEventArgs>(Отсоединить_Async_Завершена);

			Accept_Async_Completed_Event_Handler = new EventHandler<SocketAsyncEventArgs>(Accept_Async_Completed);

			Обработчик_Завершения_Отправить_Async = new EventHandler<SocketAsyncEventArgs>(Отправить_Async_Завершена);

			Обработчик_Завершения_Принять_Async = new EventHandler<SocketAsyncEventArgs>(Принять_Async_Завершена);

			Send_To_Async_Completed_Event_Handler = new EventHandler<SocketAsyncEventArgs>(Send_To_Async_Completed);

			Receive_From_Async_Completed_Event_Handler = new EventHandler<SocketAsyncEventArgs>(Receive_From_Async_Completed);
		}




		// В унаследованном классе определять метод Dispose() не нужно,
		// нужно только переопределить метод Dispose(bool Disposing)

		private bool Disposed = false;

		// Если Disposing равно true, вызов произведён из Dispose()
		// Если Disposing равно false, вызов произведён из финализатора
		protected override void Dispose(bool Disposing)
		{
			if (Disposed)
			{
				return;
			}

			if (Disposing)
			{
				/* Освобождаем управляемые ресурсы */

				SocketAsyncEventArgs Объект;

				while (Пул_SocketAsyncEventArgs.Выдать(out Объект))
				{
					Объект.Dispose();
				}
			}

			/* Освобождаем неуправляемые ресурсы */

			Disposed = true;

			// Вызываем Dispose() базового класса
			base.Dispose(Disposing);
		}
	}
}
