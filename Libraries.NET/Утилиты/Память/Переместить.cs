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
		[DllImport("msvcrt.dll", EntryPoint = "memmove", CallingConvention = CallingConvention.Cdecl, SetLastError = false)]
		private static extern void * memmove(void * destination, void * source, UInt64 count);




		/// <summary>
		/// Перемещает память.
		/// 
		/// Если область Источника и область Назначения перекрываются,
		/// обеспечивает копирование байтов Источника ДО ТОГО, как они будут перезаписаны.
		/// </summary>
		/// 
		/// <param name="Назначение">Адрес памяти, КУДА будет произведено перемещение</param>
		/// <param name="Источник">Адрес памяти, ОТКУДА будет произведено перемещение</param>
		/// <param name="Длина">Длина в байтах</param>
		public static void Переместить(byte * Назначение, byte * Источник, UInt64 Длина)
		{
			memmove
			(
				Назначение, // void * destination,
				Источник,   // void * source,
				Длина       // UInt64 count
			);
		}




		/// <summary>
		/// Перемещает память.
		/// 
		/// Если область Источника и область Назначения перекрываются,
		/// обеспечивает копирование байтов Источника ДО ТОГО, как они будут перезаписаны.
		/// </summary>
		/// 
		/// <param name="Назначение">Адрес памяти, КУДА будет произведено перемещение</param>
		/// <param name="Источник">Адрес памяти, ОТКУДА будет произведено перемещение</param>
		/// <param name="Длина">Длина в байтах</param>
		public static void Переместить(byte * Назначение, byte * Источник, int Длина)
		{
			if (Длина < 0)
			{
				throw new ArgumentException($"Длина ({Длина}) < 0");
			}




			Переместить(Назначение, Источник, (UInt64)Длина);
		}
	}
}
