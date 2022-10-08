using System;

namespace Утилиты
{
	public static partial class Расширение_ByteArray
	{
		/// <summary>
		/// Возвращает Подмассив
		/// </summary>
		/// 
		/// <param name="Смещение">Смещение, с которого начинаецца Подмассив</param>
		/// <param name="Длина">Длина Подмассива в байтах</param>
		public static byte[] Подмассив(this byte[] Байтовый_Массив, int Смещение, int Длина)
		{
			byte[] Подмассив = new byte[Длина];

			Array.Copy(Байтовый_Массив, Смещение, Подмассив, 0, Длина);

			return Подмассив;
		}
	}
}
