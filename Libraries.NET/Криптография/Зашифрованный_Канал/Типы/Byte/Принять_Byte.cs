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
		public
		async
		Task<Byte>
		Принять_Byte_Async()
		{
			byte[] Буфер = new byte[sizeof(Byte)];

			int Длина = await Принять_Async(Буфер);

			// Если получен НЕ один байт - это ошибка коммуникации
			if (Длина != sizeof(Byte))
			{
				throw new ArgumentOutOfRangeException($"При приёме Byte вместо {sizeof(Byte)} байта получено {Длина} байт");
			}

			return Буфер[0];
		}
	}
}
