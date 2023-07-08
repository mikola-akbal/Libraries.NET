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
		[DllImport("msvcrt.dll", EntryPoint = "memcmp", CallingConvention = CallingConvention.Cdecl, SetLastError = false)]
		private static extern int memcmp(void * buffer1, void * buffer2, UInt64 count);




		/// <summary>
		/// Сравнивает указанное количество байт двух областей памяти.
		/// 
		/// Возвращает знак разницы между первой отличающейся парой байтов.
		/// Возвращает 0, если две области памяти одинаковы.
		/// </summary>
		/// 
		/// <param name="Первая_Область">Адрес первой области памяти</param>
		/// <param name="Вторая_Область">Адрес второй области памяти</param>
		/// <param name="Длина">Длина в байтах</param>
		public static int Сравнить(byte * Первая_Область, byte * Вторая_Область, UInt64 Длина)
		{
			return memcmp
					(
						Первая_Область, // void * buffer1,
						Вторая_Область, // void * buffer2,
						Длина           // UInt64 count
					);
		}




		/// <summary>
		/// Сравнивает указанное количество байт двух областей памяти.
		/// 
		/// Возвращает знак разницы между первой отличающейся парой байтов.
		/// Возвращает 0, если две области памяти одинаковы.
		/// </summary>
		/// 
		/// <param name="Первая_Область">Адрес первой области памяти</param>
		/// <param name="Вторая_Область">Адрес второй области памяти</param>
		/// <param name="Длина">Длина в байтах</param>
		public static int Сравнить(byte * Первая_Область, byte * Вторая_Область, int Длина)
		{
			if (Длина < 0)
			{
				throw new ArgumentException($"Длина ({Длина}) < 0");
			}




			return Сравнить(Первая_Область, Вторая_Область, (UInt64)Длина);
		}
	}
}
