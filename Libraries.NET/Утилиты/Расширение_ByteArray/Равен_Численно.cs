using System;

namespace Утилиты
{
	public static partial class Расширение_ByteArray
	{
		/// <summary>
		/// Возвращает bool - равен ли массив сравниваемому массиву численно
		/// </summary>
		/// 
		/// <remarks>
		/// Два массива равны численно, если имеют одинаковую длину и одинаковое содержание всех байтов
		/// </remarks>
		public static bool Равен_Численно(this byte[] Массив, byte[] Сравниваемый_Массив)
		{
			if (Массив == null)
			{
				throw new ArgumentNullException($"Массив == null");
			}

			if (Сравниваемый_Массив == null)
			{
				throw new ArgumentNullException($"Сравниваемый_Массив == null");
			}




			if (Массив.Length != Сравниваемый_Массив.Length)
			{
				return false;
			}

			int Длина = Массив.Length; // Равная длина массивов

			if (Длина == 0)
			{
				return true;
			}




			unsafe
			{
				fixed (byte * Указатель_На_Массив = Массив,
							  Указатель_На_Сравниваемый_Массив = Сравниваемый_Массив)
				{
					return Память.Одинакова(
												Первая_Область: Указатель_На_Массив,
												Вторая_Область: Указатель_На_Сравниваемый_Массив,
												Длина: Длина
											);
				}
			}
		}
	}
}
