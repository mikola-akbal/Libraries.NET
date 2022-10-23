using System;
using System.Runtime.InteropServices;

namespace Утилиты
{
	unsafe public static partial class Память
	{
		/// <summary>
		/// Устанавливает указанную область памяти нулями
		/// </summary>
		/// 
		/// <param name="Адрес">Адрес памяти, начиная с которого будет произведено обнуление</param>
		/// <param name="Длина">Длина области памяти в байтах</param>
		public static void Обнулить(byte * Адрес, UInt64 Длина)
		{
			Установить(Адрес, Значение: 0x00, Длина);
		}




		/// <summary>
		/// Устанавливает указанную область памяти нулями
		/// </summary>
		/// 
		/// <param name="Адрес">Адрес памяти, начиная с которого будет произведено обнуление</param>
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
