using System;

namespace Утилиты
{
	public static partial class Байтовый_Массив
	{
		/// <summary>
		/// Возвращает bool - равны ли два байтовых массива численно
		/// </summary>
		/// 
		/// <remarks>
		/// Два массива равны численно, если имеют одинаковую длину и одинаковое содержание всех байтов
		/// </remarks>
		public static bool Равны_Численно(byte[] Первый, byte[] Второй)
		{
			if (Первый == null)
			{
				throw new ArgumentNullException($"Первый == null");
			}

			if (Второй == null)
			{
				throw new ArgumentNullException($"Второй == null");
			}




			if (Первый.Length != Второй.Length)
			{
				return false;
			}

			int Длина = Первый.Length; // Равная длина массивов

			if (Длина == 0)
			{
				return true;
			}




			unsafe
			{
				fixed (byte * Указатель_На_Первый = Первый,
							  Указатель_На_Второй = Второй)
				{
					return Память.Одинакова(
												Первая_Область: Указатель_На_Первый,
												Вторая_Область: Указатель_На_Второй,
												Длина: Длина
											);
				}
			}
		}
	}
}
