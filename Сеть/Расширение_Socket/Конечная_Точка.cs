using System;
using System.Net;
using System.Net.Sockets;
using Потоки;

namespace Сеть
{
	public static partial class Расширение_Socket
	{
		/// <summary>
		/// Возвращает локальную конечную точку IPEndPoint
		/// </summary>
		/// 
		/// <remarks>
		/// 
		/// </remarks>
		public static IPEndPoint Локальная_Конечная_Точка(this Socket Socket)
		{
			return Socket.LocalEndPoint as IPEndPoint;
		}




		/// <summary>
		/// Возвращает удалённую конечную точку IPEndPoint
		/// </summary>
		/// 
		/// <remarks>
		/// 
		/// </remarks>
		public static IPEndPoint Удалённая_Конечная_Точка(this Socket Socket)
		{
			return Socket.RemoteEndPoint as IPEndPoint;
		}
	}
}
