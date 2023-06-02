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
		/// Принимает Int32? через Зашифрованный Канал.
		/// Возвращает принятый Int32?.
		/// </summary>
		public
		async
		Task<Int32?>
		Принять_Int32_Null_Async()
		{
			const int Длина_Пакета = sizeof(Int32);

			byte[] Буфер = new byte[Длина_Пакета];

			int Длина = await Принять_Async(Буфер);

			if (Длина == Длина_Пакета)
			{
				Int32 Число;

				unsafe
				{
					fixed (byte * Указатель_На_Буфер = Буфер)
					{
						Число = *(Int32 *)Указатель_На_Буфер;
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
				throw new ArgumentOutOfRangeException($"При приёме Int32? вместо {Длина_Пакета} или 0 байт получено {Длина} байт");
			}
		}
	}
}
