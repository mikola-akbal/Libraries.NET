using System;

namespace Криптография
{
	public partial class RIPEMD160
	{
		/// <summary>
		/// Равен ли Первый Хэш Второму
		/// </summary>
		public static bool Хэши_Равны_Численно(byte[] Первый_Хэш, byte[] Второй_Хэш)
		{
			if (Первый_Хэш == null)
			{
				throw new ArgumentNullException("Хэш не может быть равен null");
			}

			if (Первый_Хэш.Length != Длина_Хэша)
			{
				throw new ArgumentOutOfRangeException($"Длина Первого Хэша ({Первый_Хэш.Length}) не равна {Длина_Хэша} байтам");
			}

			if (Второй_Хэш == null)
			{
				throw new ArgumentNullException("Хэш не может быть равен null");
			}

			if (Второй_Хэш.Length != Длина_Хэша)
			{
				throw new ArgumentOutOfRangeException($"Длина Второго Хэша ({Второй_Хэш.Length}) не равна {Длина_Хэша} байтам");
			}




			unsafe
			{
				fixed (byte * Указатель_На_Первый_Хэш = Первый_Хэш,
							  Указатель_На_Второй_Хэш = Второй_Хэш)
				{
					int Количество_UInt64 = Длина_Хэша / sizeof(UInt64);

					int Остаток_Byte = Длина_Хэша % sizeof(UInt64);




					for (int Индекс = 0; Индекс < Количество_UInt64; Индекс++)
					{
						if (*((UInt64 *)Указатель_На_Первый_Хэш + Индекс) != *((UInt64 *)Указатель_На_Второй_Хэш + Индекс))
						{
							return false;
						}
					}




					for (int Индекс = 0; Индекс < Остаток_Byte; Индекс++)
					{
						if (*(Указатель_На_Первый_Хэш + Количество_UInt64 * sizeof(UInt64) + Индекс) != *(Указатель_На_Второй_Хэш + Количество_UInt64 * sizeof(UInt64) + Индекс))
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
