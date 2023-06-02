using System;
using System.Net.Sockets;
using System.Threading.Tasks;




namespace Сеть
{
	public
	static
	partial
	class
	Расширение_Socket
	{
		/// <summary>
		/// Принимает данные из соединённого сокета.
		/// Возвращает количество принятых байт (которое всегда больше 0).
		/// В случае закрытия соединения выбрасывает Корректное_Закрытие_Соединения.
		/// </summary>
		/// 
		/// <remarks>
		/// 
		/// </remarks>
		/// 
		/// <param name="Буфер">Буфер, в который нужно сохранить принимаемые данные</param>
		/// <param name="Смещение">Смещение в буфере, с которого начинается область для сохранения данных</param>
		/// <param name="Длина">Длина области для сохранения данных в байтах</param>
		public
		static
		async
		Task<int>
		Принять_Async
		(
			this Socket Socket,
			byte[] Буфер,
			int Смещение,
			int Длина
		)
		{
			var Сегмент_Массива = new ArraySegment<byte>(Буфер, Смещение, Длина);




			int Получено = await Socket.ReceiveAsync(Сегмент_Массива, SocketFlags.None);

			if (Получено < 0)
			{
				throw new Exception($"Получено < 0 - так быть не должно");
			}

			// Похоже, что 0 полученных байт означает корректное закрытие соединения
			if (Получено == 0)
			{
				throw new Корректное_Закрытие_Соединения();
			}




			return Получено;
		}




		/// <summary>
		/// Принимает данные из соединённого сокета.
		/// Возвращает количество принятых байт (которое всегда больше 0).
		/// В случае закрытия соединения выбрасывает Корректное_Закрытие_Соединения.
		/// </summary>
		/// 
		/// <remarks>
		/// 
		/// </remarks>
		/// 
		/// <param name="Буфер">Буфер, в который нужно сохранить принимаемые данные</param>
		public
		static
		async
		Task<int>
		Принять_Async
		(
			this Socket Socket,
			byte[] Буфер
		)
		{
			return await Принять_Async(Socket, Буфер, 0, Буфер.Length);
		}
	}
}
