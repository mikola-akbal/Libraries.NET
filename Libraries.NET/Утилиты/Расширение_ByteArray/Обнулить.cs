using System;

namespace Утилиты
{
	public static partial class Расширение_ByteArray
	{
		/// <summary>
		/// Заполняет указанную область Массива нулями
		/// </summary>
		/// 
		/// <param name="Смещение">Смещение, с которого начинается область для заполнения нулями</param>
		/// <param name="Длина">Длина области для заполнения в байтах</param>
		public static void Обнулить(this byte[] Массив, int Смещение, int Длина)
		{
			Байтовый_Массив.Обнулить(Массив, Смещение, Длина);
		}




		/// <summary>
		/// Заполняет Массив нулями
		/// </summary>
		public static void Обнулить(this byte[] Массив)
		{
			Байтовый_Массив.Обнулить(Массив);
		}
	}
}
