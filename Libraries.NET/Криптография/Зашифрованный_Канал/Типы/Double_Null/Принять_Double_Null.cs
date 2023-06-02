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
		/// Принимает Double? через Зашифрованный Канал.
		/// Возвращает принятый Double?.
		/// </summary>
		/// 
		/// <remarks>
		/// Имей в виду, что переданное по сети число может оказаться НЕЧИСЛОМ - NaN,
		/// по отношению к которому операторы сравнения не определены
		/// </remarks>
		/// 
		/// <param name="Таймаут">
		/// Таймаут в миллисекундах, после которого сокетная операция ReceiveAsync() выбрасывает исключение SocketException -
		/// в случае, если за указанное время данные не были получены.
		/// Может быть Timeout.Infinite.
		/// </param>
		public async Task<Double?> Принять_Double_Null_Async(int Таймаут)
		{
			const int Длина_Пакета = sizeof(Double);

			byte[] Буфер = new byte[Длина_Пакета];

			int Длина = await Принять_Async(Буфер, Таймаут);

			if (Длина == Длина_Пакета)
			{
				Double Число;

				unsafe
				{
					fixed (byte * Указатель_На_Буфер = Буфер)
					{
						Число = *(Double *)Указатель_На_Буфер;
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
				throw new ArgumentOutOfRangeException($"При приёме Double? вместо {Длина_Пакета} или 0 байт получено {Длина} байт");
			}
		}
	}
}
