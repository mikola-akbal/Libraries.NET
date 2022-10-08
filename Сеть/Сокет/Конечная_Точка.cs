using System;
using System.Net;
using System.Net.Sockets;
using Потоки;

namespace Сеть
{
	public partial class Сокет
	{
		/// <summary>
		/// Возвращает локальную конечную точку IPEndPoint
		/// </summary>
		public IPEndPoint Локальная_Конечная_Точка
		{
			get
			{
				return LocalEndPoint as IPEndPoint;
			}
		}




		/// <summary>
		/// Возвращает удалённую конечную точку IPEndPoint
		/// </summary>
		public IPEndPoint Удалённая_Конечная_Точка
		{
			get
			{
				return RemoteEndPoint as IPEndPoint;
			}
		}
	}
}
