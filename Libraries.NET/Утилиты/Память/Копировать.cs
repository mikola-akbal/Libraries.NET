using System;
using System.Runtime.InteropServices;




namespace Утилиты
{
	unsafe
	public
	static
	partial
	class
	Память
	{
		[DllImport("msvcrt.dll", EntryPoint = "memcpy", CallingConvention = CallingConvention.Cdecl, SetLastError = false)]
		private static extern void * memcpy(void * destination, void * source, UInt64 count);




		/// <summary>
		/// Копирует память
		/// </summary>
		/// 
		/// <param name="Назначение">Адрес памяти, КУДА будет произведено копирование</param>
		/// <param name="Источник">Адрес памяти, ОТКУДА будет произведено копирование</param>
		/// <param name="Длина">Длина в байтах</param>
		public static void Копировать(byte * Назначение, byte * Источник, UInt64 Длина)
		{
			memcpy
			(
				Назначение, // void * destination
				Источник,   // void * source
				Длина       // UInt64 count
			);
		}




		/// <summary>
		/// Копирует память
		/// </summary>
		/// 
		/// <param name="Назначение">Адрес памяти, КУДА будет произведено копирование</param>
		/// <param name="Источник">Адрес памяти, ОТКУДА будет произведено копирование</param>
		/// <param name="Длина">Длина в байтах</param>
		public static void Копировать(byte * Назначение, byte * Источник, int Длина)
		{
			if (Длина < 0)
			{
				throw new ArgumentException($"Длина ({Длина}) < 0");
			}




			Копировать(Назначение, Источник, (UInt64)Длина);
		}
	}
}
