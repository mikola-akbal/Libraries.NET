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
		public
		async
		Task<Byte?>
		Принять_Byte_Null_Async()
		{
			byte[] Буфер = new byte[sizeof(Byte)];

			int Длина = await Принять_Async(Буфер);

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
