using System;
using System.Threading.Tasks;

namespace Криптография
{
	public partial class Зашифрованный_Канал
	{
		/// <summary>
		/// Принимает SHA256 через Зашифрованный Канал.
		/// Проверяет корректность длины Хэша, в случае ошибки выбрасывает ArgumentOutOfRangeException с описанием.
		/// Возвращает принятый Хэш SHA256.
		/// </summary>
		/// 
		/// <param name="Таймаут">
		/// Таймаут в миллисекундах, после которого сокетная операция ReceiveAsync() выбрасывает исключение SocketException -
		/// в случае, если за указанное время данные не были получены.
		/// Может быть Timeout.Infinite.
		/// </param>
		public async Task<byte[]> Принять_SHA256_Async(int Таймаут)
		{
			byte[] Буфер = new byte[SHA256.Длина_Хэша];

			int Длина = await Принять_Async(Буфер, Таймаут);

			if (Длина != SHA256.Длина_Хэша)
			{
				throw new ArgumentOutOfRangeException($"При приёме SHA256, длина принятого массива ({Длина}) не равна ({SHA256.Длина_Хэша}) байтам");
			}

			return Буфер;
		}
	}
}
