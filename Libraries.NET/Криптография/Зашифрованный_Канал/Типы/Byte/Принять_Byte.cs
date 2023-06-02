using System;
using System.Threading.Tasks;




namespace Криптография
{
	public
	partial
	class
	Зашифрованный_Канал
	{
		/// <summary>
		/// Принимает Byte через Зашифрованный Канал.
		/// Возвращает принятый Byte.
		/// </summary>
		/// 
		/// <param name="Таймаут">
		/// Таймаут в миллисекундах, после которого сокетная операция ReceiveAsync() выбрасывает исключение SocketException -
		/// в случае, если за указанное время данные не были получены.
		/// Может быть Timeout.Infinite.
		/// </param>
		public async Task<Byte> Принять_Byte_Async(int Таймаут)
		{
			byte[] Буфер = new byte[sizeof(Byte)];

			int Длина = await Принять_Async(Буфер, Таймаут);

			// Если получен НЕ один байт - это ошибка коммуникации
			if (Длина != sizeof(Byte))
			{
				throw new ArgumentOutOfRangeException($"При приёме Byte вместо {sizeof(Byte)} байта получено {Длина} байт");
			}

			return Буфер[0];
		}
	}
}
