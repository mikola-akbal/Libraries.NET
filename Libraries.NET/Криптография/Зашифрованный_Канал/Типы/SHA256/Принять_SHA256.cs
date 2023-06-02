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
		/// Принимает SHA256 через Зашифрованный Канал.
		/// Проверяет корректность длины Хэша, в случае ошибки выбрасывает ArgumentOutOfRangeException с описанием.
		/// Возвращает принятый Хэш SHA256.
		/// </summary>
		public
		async
		Task<byte[]>
		Принять_SHA256_Async()
		{
			byte[] Буфер = new byte[SHA256.Длина];

			int Длина = await Принять_Async(Буфер);

			if (Длина != SHA256.Длина)
			{
				throw new ArgumentOutOfRangeException($"При приёме SHA256, длина принятого массива ({Длина}) не равна ({SHA256.Длина}) байтам");
			}

			return Буфер;
		}
	}
}
