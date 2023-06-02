using System;
using System.Net.Sockets;




namespace Сеть
{
	/// <summary>
	/// Канал Сообщений
	/// </summary>
	public
	partial
	class
	Канал_Сообщений
	{
		/// <summary>
		/// Соединённый сокет, через который передаются Сообщения
		/// </summary>
		public Socket Сокет { get; private set; }







		/// <summary>
		/// Создаёт Канал Сообщений
		/// </summary>
		/// 
		/// <param name="Сокет">Соединённый сокет, через который будут передаваться Сообщения</param>
		public
		Канал_Сообщений(Socket Сокет)
		{
			if (Сокет == null)
			{
				throw new ArgumentNullException("Сокет не может быть равен null");
			}

			if (Сокет.Connected == false)
			{
				throw new ArgumentException("Сокет не соединён");
			}




			this.Сокет = Сокет;
		}
	}
}
