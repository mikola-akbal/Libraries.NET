using System;
using Утилиты;

namespace Криптография
{
	public partial class RIPEMD160
	{
		/// <summary>
		/// Равен ли Первый Хэш Второму численно
		/// </summary>
		public static bool Равны_Численно(byte[] Первый_Хэш, byte[] Второй_Хэш)
		{
			if (Первый_Хэш == null)
			{
				throw new ArgumentNullException($"Первый_Хэш == null");
			}

			if (Первый_Хэш.Length != Длина)
			{
				throw new ArgumentOutOfRangeException($"Первый_Хэш.Length ({Первый_Хэш.Length}) != Длина ({Длина})");
			}

			if (Второй_Хэш == null)
			{
				throw new ArgumentNullException($"Второй_Хэш == null");
			}

			if (Второй_Хэш.Length != Длина)
			{
				throw new ArgumentOutOfRangeException($"Второй_Хэш.Length ({Второй_Хэш.Length}) != Длина ({Длина})");
			}




			unsafe
			{
				fixed (byte * Указатель_На_Первый_Хэш = Первый_Хэш,
							  Указатель_На_Второй_Хэш = Второй_Хэш)
				{
					return Память.Одинакова(
												Первая_Область: Указатель_На_Первый_Хэш,
												Вторая_Область: Указатель_На_Второй_Хэш,
												Длина: Длина
											);
				}
			}
		}
	}
}
