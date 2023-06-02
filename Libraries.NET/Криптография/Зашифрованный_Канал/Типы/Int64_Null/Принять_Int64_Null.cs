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
		/// Принимает Int64? через Зашифрованный Канал.
		/// Возвращает принятый Int64?.
		/// </summary>
		/// 
		/// <param name="Таймаут">
		/// Таймаут в миллисекундах, после которого сокетная операция ReceiveAsync() выбрасывает исключение SocketException -
		/// в случае, если за указанное время данные не были получены.
		/// Может быть Timeout.Infinite.
		/// </param>
		public async Task<Int64?> Принять_Int64_Null_Async(int Таймаут)
		{
			const int Длина_Пакета = sizeof(Int64);

			byte[] Буфер = new byte[Длина_Пакета];

			int Длина = await Принять_Async(Буфер, Таймаут);

			if (Длина == Длина_Пакета)
			{
				Int64 Число;

				unsafe
				{
					fixed (byte * Указатель_На_Буфер = Буфер)
					{
						Число = *(Int64 *)Указатель_На_Буфер;
					}
				}

				return Число;
			}

			// Пустой пакет
			else if (Длина == 0)
			{
				// Пустой пакет означает null, возвращаем null
				return null;
			}

			// Иначе - получен пакет какого-то другого размера - ошибка коммуникации
			else
			{
				throw new ArgumentOutOfRangeException($"При приёме Int64? вместо {Длина_Пакета} или 0 байт получено {Длина} байт");
			}
		}
	}
}
