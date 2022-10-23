using System;
using System.Runtime.InteropServices;

namespace Утилиты
{
	unsafe public static partial class Память
	{
		[DllImport("msvcrt.dll", EntryPoint = "memset", CallingConvention = CallingConvention.Cdecl, SetLastError = false)]
		private static extern void * memset(void * destination, int ch, UInt64 count);




		/// <summary>
		/// Устанавливает память указанным значением
		/// </summary>
		/// 
		/// <param name="Адрес">Адрес памяти, начиная с которого будет произведена установка</param>
		/// <param name="Значение">Значение, которым устанавливается память</param>
		/// <param name="Длина">Длина области памяти в байтах</param>
		public static void Установить(byte * Адрес, byte Значение, UInt64 Длина)
		{
			memset
			(
				Адрес,    // void * destination
				Значение, // int ch
				Длина     // UInt64 count
			);
		}




		/// <summary>
		/// Устанавливает память указанным значением
		/// </summary>
		/// 
		/// <param name="Адрес">Адрес памяти, начиная с которого будет произведена установка</param>
		/// <param name="Значение">Значение, которым устанавливается память</param>
		/// <param name="Длина">Длина области памяти в байтах</param>
		public static void Установить(byte * Адрес, byte Значение, int Длина)
		{
			if (Длина < 0)
			{
				throw new ArgumentException($"Длина ({Длина}) < 0");
			}




			Установить(Адрес, Значение, (UInt64)Длина);
		}
	}
}
