using System;

namespace Криптография
{
	public partial class SHA256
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
					for (int Индекс = 0; Индекс < Длина_Хэша / sizeof(UInt64); Индекс++)
					{
						if (*((UInt64 *)Указатель_На_Первый_Хэш + Индекс) != *((UInt64 *)Указатель_На_Второй_Хэш + Индекс))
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
