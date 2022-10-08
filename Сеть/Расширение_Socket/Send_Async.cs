using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Потоки;

namespace Сеть
{
	public static partial class Расширение_Socket
	{
		/// <summary>
		/// Отправляет данные в соединённый сокет.
		/// Возвращает количество отправленных байт.
		/// </summary>
		/// 
		/// <remarks>
		/// 
		/// </remarks>
		/// 
		/// <param name="Буфер">Буфер, содержащий отправляемые данные</param>
		/// <param name="Смещение">Смещение в буфере, с которого начинаются отправляемые данные</param>
		/// <param name="Длина">Длина отправляемых данных в байтах</param>
		public static async Task<int> Send_Async(this Socket Socket, byte[] Буфер, int Смещение, int Длина)
		{
			var Сегмент_Массива = new ArraySegment<byte>(Буфер, Смещение, Длина);

			int Отправлено = await Socket.SendAsync(Сегмент_Массива, SocketFlags.None);

			return Отправлено;
		}




		/// <summary>
		/// Отправляет данные в соединённый сокет.
		/// Возвращает количество отправленных байт.
		/// </summary>
		/// 
		/// <remarks>
		/// 
		/// </remarks>
		/// 
		/// <param name="Буфер">Буфер, содержащий отправляемые данные</param>
		public static async Task<int> Send_Async(this Socket Socket, byte[] Буфер)
		{
			return await Send_Async(Socket, Буфер, 0, Буфер.Length);
		}
	}
}
