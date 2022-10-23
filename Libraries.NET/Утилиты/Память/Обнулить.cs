using System;
using System.Runtime.InteropServices;

namespace Утилиты
{
	unsafe public static partial class Память
	{
		/// <summary>
		/// Заполняет указанную область памяти нулями
		/// </summary>
		/// 
		/// <param name="Адрес">Адрес памяти, с которого начинается область для заполнения нулями</param>
		/// <param name="Длина">Длина области памяти в байтах</param>
		public static void Обнулить(byte * Адрес, UInt64 Длина)
		{
			Заполнить(Адрес, Длина, Значение: 0x00);
		}




		/// <summary>
		/// Заполняет указанную область памяти нулями
		/// </summary>
		/// 
		/// <param name="Адрес">Адрес памяти, с которого начинается область для заполнения нулями</param>
		/// <param name="Длина">Длина области памяти в байтах</param>
		public static void Обнулить(byte * Адрес, int Длина)
		{
			if (Длина < 0)
			{
				throw new ArgumentException($"Длина ({Длина}) < 0");
			}




			Обнулить(Адрес, (UInt64)Длина);
		}
	}
}
