using System;
using System.Threading.Tasks;

namespace Криптография
{
	public partial class Зашифрованный_Канал
	{
		/// <summary>
		/// Отправляет SHA256 через Зашифрованный Канал.
		/// SHA256 - это байтовый массив длиной 32 байта.
		/// </summary>
		/// 
		/// <param name="SHA256">
		/// Хэш SHA256, который нужно отправить, -
		/// байтовый массив длиной 32 байта
		/// </param>
		public async Task Отправить_SHA256_Async(byte[] SHA256)
		{
			if (SHA256 == null)
			{
				throw new ArgumentNullException("SHA256 не может быть равен null");
			}

			if (SHA256.Length != Криптография.SHA256.Длина_Хэша)
			{
				throw new ArgumentOutOfRangeException($"Длина переданного массива ({SHA256.Length}) не равна ({Криптография.SHA256.Длина_Хэша}) байтам");
			}




			await Отправить_Async(SHA256);
		}
	}
}
