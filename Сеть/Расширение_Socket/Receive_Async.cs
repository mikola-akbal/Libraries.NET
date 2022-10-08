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
		/// Принимает данные из соединённого сокета.
		/// Возвращает количество принятых байт.
		/// </summary>
		/// 
		/// <remarks>
		/// 
		/// </remarks>
		/// 
		/// <param name="Буфер">Буфер, в который нужно сохранить принимаемые данные</param>
		/// <param name="Смещение">Смещение в буфере, с которого начинается область для сохранения данных</param>
		/// <param name="Длина">Длина области для сохранения данных в байтах</param>
		public static async Task<int> Receive_Async(this Socket Socket, byte[] Буфер, int Смещение, int Длина)
		{
			var Сегмент_Массива = new ArraySegment<byte>(Буфер, Смещение, Длина);

			int Получено = await Socket.ReceiveAsync(Сегмент_Массива, SocketFlags.None);

			return Получено;
		}




		/// <summary>
		/// Принимает данные из соединённого сокета.
		/// Возвращает количество принятых байт.
		/// </summary>
		/// 
		/// <remarks>
		/// 
		/// </remarks>
		/// 
		/// <param name="Буфер">Буфер, в который нужно сохранить принимаемые данные</param>
		public static async Task<int> Receive_Async(this Socket Socket, byte[] Буфер)
		{
			return await Receive_Async(Socket, Буфер, 0, Буфер.Length);
		}
	}
}
