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
		/// Принимает Время UTC Nullable через Зашифрованный Канал.
		/// Возвращает DateTime? с Видом времени UTC.
		/// </summary>
		/// 
		/// <param name="Таймаут">
		/// Таймаут в миллисекундах, после которого сокетная операция ReceiveAsync() выбрасывает исключение SocketException -
		/// в случае, если за указанное время данные не были получены.
		/// Может быть Timeout.Infinite.
		/// </param>
		public async Task<DateTime?> Принять_UTC_Null_Async(int Таймаут)
		{
			// Размер пакета в байтах - принимаем только Int64 с числом тиков
			const int Длина_Пакета = sizeof(Int64);

			byte[] Буфер = new byte[Длина_Пакета];

			int Длина = await Принять_Async(Буфер, Таймаут);

			// Если получен пакет с числом тиков
			if (Длина == Длина_Пакета)
			{
				Int64 Число_Тиков;

				unsafe
				{
					fixed (byte * Указатель_На_Буфер = Буфер)
					{
						Число_Тиков = *(Int64 *)Указатель_На_Буфер;
					}
				}

				// Создаём DateTime с этим Числом Тиков и типом UTC
				// В случае некорректного Числа Тиков будет выброшено ArgumentOutOfRangeException
				DateTime Результат = new DateTime(Число_Тиков, DateTimeKind.Utc);

				return Результат;
			}

			// Иначе, если получен пустой пакет
			else if (Длина == 0)
			{
				// Пустой пакет означает null, возвращаем null
				return null;
			}

			// Иначе - получен пакет какого-то другого размера - ошибка коммуникации
			else
			{
				throw new ArgumentOutOfRangeException($"При приёме Времени UTC Nullable вместо {Длина_Пакета} или 0 байт получено {Длина} байт");
			}
		}
	}
}
