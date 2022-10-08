using System;

namespace Утилиты
{
	public static partial class Расширение_ByteArray
	{
		/// <summary>
		/// Возвращает bool - равен ли указанный массив текущему численно
		/// </summary>
		/// 
		/// <remarks>
		/// Два массива равны численно, если имеют одинаковую длину и одинаковое содержание всех байтов
		/// </remarks>
		public static bool Численно_Равен(this byte[] Массив, byte[] Сравниваемый_Массив)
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

			int Длина = Массив.Length;




			int Количество_UInt64 = Длина / sizeof(UInt64);

			int Остаток = Длина % sizeof(UInt64);




			unsafe
			{
				fixed (byte * Указатель_На_Массив = Массив,
							  Указатель_На_Сравниваемый_Массив = Сравниваемый_Массив)
				{
					for (int Индекс = 0; Индекс < Количество_UInt64; Индекс++)
					{
						if (*((UInt64 *)Указатель_На_Массив + Индекс) != *((UInt64 *)Указатель_На_Сравниваемый_Массив + Индекс))
						{
							return false;
						}
					}

					for (int Индекс = 0; Индекс < Остаток; Индекс++)
					{
						if (*(Указатель_На_Массив + Количество_UInt64 * sizeof(UInt64) + Индекс) != *(Указатель_На_Сравниваемый_Массив + Количество_UInt64 * sizeof(UInt64) + Индекс))
						{
							return false;
						}
					}
				}
			}




			return true;
		}
	}
}
