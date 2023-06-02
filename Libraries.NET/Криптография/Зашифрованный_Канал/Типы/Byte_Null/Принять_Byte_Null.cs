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
		/// Принимает Byte? через Зашифрованный Канал.
		/// Возвращает принятый Byte?.
		/// </summary>
		/// 
		/// <param name="Таймаут">
		/// Таймаут в миллисекундах, после которого сокетная операция ReceiveAsync() выбрасывает исключение SocketException -
		/// в случае, если за указанное время данные не были получены.
		/// Может быть Timeout.Infinite.
		/// </param>
		public async Task<Byte?> Принять_Byte_Null_Async(int Таймаут)
		{
			byte[] Буфер = new byte[sizeof(Byte)];

			int Длина = await Принять_Async(Буфер, Таймаут);

			// Если получен один байт
			if (Длина == sizeof(Byte))
			{
				// Возвращаем полученный байт
				return Буфер[0];
			}

			// Иначе - получен пустой пакет
			else
			{
				// Пустой пакет означает null, возвращаем null
				return null;
			}
		}
	}
}
