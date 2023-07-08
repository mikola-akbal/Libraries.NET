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
		[DllImport("msvcrt.dll", EntryPoint = "memset", CallingConvention = CallingConvention.Cdecl, SetLastError = false)]
		private static extern void * memset(void * destination, int ch, UInt64 count);




		/// <summary>
		/// Заполняет область памяти указанным значением
		/// </summary>
		/// 
		/// <param name="Адрес">Адрес памяти, с которого начинается область для заполнения</param>
		/// <param name="Длина">Длина области для заполнения в байтах</param>
		/// <param name="Значение">Значение, которое будет положено в каждый байт заполняемой области</param>
		public static void Заполнить(byte * Адрес, UInt64 Длина, byte Значение)
		{
			memset
			(
				Адрес,    // void * destination
				Значение, // int ch
				Длина     // UInt64 count
			);
		}




		/// <summary>
		/// Заполняет область памяти указанным значением
		/// </summary>
		/// 
		/// <param name="Адрес">Адрес памяти, с которого начинается область для заполнения</param>
		/// <param name="Длина">Длина области для заполнения в байтах</param>
		/// <param name="Значение">Значение, которое будет положено в каждый байт заполняемой области</param>
		public static void Заполнить(byte * Адрес, int Длина, byte Значение)
		{
			if (Длина < 0)
			{
				throw new ArgumentException($"Длина ({Длина}) < 0");
			}




			Заполнить(Адрес, (UInt64)Длина, Значение);
		}
	}
}
