using System;
using System.Runtime.InteropServices;

namespace Утилиты
{
	unsafe public static partial class Память
	{
		/// <summary>
		/// Возвращает bool - одинаковы ли указанные области памяти
		/// </summary>
		/// 
		/// <param name="Первая_Область">Адрес первой области памяти</param>
		/// <param name="Вторая_Область">Адрес второй области памяти</param>
		/// <param name="Длина">Длина в байтах</param>
		public static bool Одинакова(byte * Первая_Область, byte * Вторая_Область, UInt64 Длина)
		{
			int Результат = Сравнить(Первая_Область, Вторая_Область, Длина);

			if (Результат == 0)
			{
				return true;
			}
			else
			{
				return false;
			}
		}




		/// <summary>
		/// Возвращает bool - одинаковы ли указанные области памяти
		/// </summary>
		/// 
		/// <param name="Первая_Область">Адрес первой области памяти</param>
		/// <param name="Вторая_Область">Адрес второй области памяти</param>
		/// <param name="Длина">Длина в байтах</param>
		public static bool Одинакова(byte * Первая_Область, byte * Вторая_Область, int Длина)
		{
			if (Длина < 0)
			{
				throw new ArgumentException($"Длина ({Длина}) < 0");
			}




			return Одинакова(Первая_Область, Вторая_Область, (UInt64)Длина);
		}
	}
}
