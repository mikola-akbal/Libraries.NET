using System;
using System.Net;
using System.Net.Sockets;
using Потоки;

namespace Сеть
{
	public partial class Сокет
	{
		/// <summary>
		/// Пул SocketAsyncEventArgs
		/// </summary>
		/// 
		/// <remarks>
		/// Общий пул SocketAsyncEventArgs нужен для того, чтобы сделать асинхронные методы потокобезопасными.
		/// 
		/// Сокетные операции, обычно, выполняются последовательно, в разное время,
		/// и содержание нескольких пулов с довольно крупными объектами SocketAsyncEventArgs является избыточным.
		/// Размер объекта SocketAsyncEventArgs - около 450 байт (так говорит профилировщик кучи).
		/// 
		/// Обработчик завершения вызова Completed и буфер устанавливаются для объектов SocketAsyncEventArgs
		/// перед каждым использованием и удаляются перед каждым возвращением в этот общий пул.
		/// </remarks>
		private readonly Конкурентный_Пул<SocketAsyncEventArgs> Пул_SocketAsyncEventArgs = new Конкурентный_Пул<SocketAsyncEventArgs>();




		/// <summary>
		/// Выдаёт SocketAsyncEventArgs - из пула или создаёт новый
		/// </summary>
		private SocketAsyncEventArgs Выдать_SocketAsyncEventArgs()
		{
			SocketAsyncEventArgs SocketAsyncEventArgs;

			if (!Пул_SocketAsyncEventArgs.Выдать(out SocketAsyncEventArgs))
			{
				SocketAsyncEventArgs = new SocketAsyncEventArgs();
			}

			return SocketAsyncEventArgs;
		}
	}
}
