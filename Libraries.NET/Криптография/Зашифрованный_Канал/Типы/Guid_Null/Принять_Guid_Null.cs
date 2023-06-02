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
		/// Принимает Guid? через Зашифрованный Канал.
		/// Возвращает принятый Guid?.
		/// </summary>
		public
		async
		Task<Guid?>
		Принять_Guid_Null_Async()
		{
			const int Длина_Пакета = 16;

			byte[] Буфер = new byte[Длина_Пакета];

			int Длина = await Принять_Async(Буфер);

			if (Длина == Длина_Пакета)
			{
				return new Guid(Буфер);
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
				throw new ArgumentOutOfRangeException($"При приёме Guid? вместо {Длина_Пакета} или 0 байт получено {Длина} байт");
			}
		}
	}
}
