using System;
using System.Text;

namespace Криптография
{
	public
	static
	partial
	class
	RIPEMD160
	{
		/// <summary>
		/// Вычисляет и возвращает 20-байтовый хэш RIPEMD160
		/// </summary>
		/// 
		/// <param name="Буфер">Буфер, содержащий область, хэш которой нужно вычислить</param>
		/// <param name="Смещение">Смещение в Буфере, с которого начинается область</param>
		/// <param name="Длина">Длина области в байтах</param>
		public
		static
		byte[]
		Вычислить_Хэш
		(
			byte[] Буфер,
			int Смещение,
			int Длина
		)
		{
			var Вычислитель = Получить_Вычислитель();

			byte[] Хэш = Вычислитель.ComputeHash(Буфер, Смещение, Длина);

			Вернуть_Вычислитель(Вычислитель);




			return Хэш;
		}




		/// <summary>
		/// Вычисляет и возвращает 20-байтовый хэш RIPEMD160
		/// </summary>
		/// 
		/// <param name="Буфер">Буфер, хэш которого нужно вычислить</param>
		public
		static
		byte[]
		Вычислить_Хэш(byte[] Буфер)
		{
			return Вычислить_Хэш(Буфер, Смещение: 0, Длина: Буфер.Length);
		}
	}
}
