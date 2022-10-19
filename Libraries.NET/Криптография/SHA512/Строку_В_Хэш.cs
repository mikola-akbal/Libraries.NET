using System;

namespace Криптография
{
	public partial class SHA512
	{
		/// <summary>
		/// Возвращает хэш SHA512, сформированный из шестнадцатеричной строки.
		/// Строка должна иметь длину 128 знаков и содержать только шестнадцатеричные цифры.
		/// </summary>
		public static byte[] Строку_В_Хэш(string Строка)
		{
			if (Строка == null)
			{
				throw new ArgumentNullException("Строка == null");
			}

			if (Строка.Length != 128)
			{
				throw new ArgumentOutOfRangeException($"Строка.Length ({Строка.Length}) != 128");
			}




			byte[] Хэш = new byte[Длина_Хэша];

			for (int Индекс = 0; Индекс < Длина_Хэша; Индекс++)
			{
				string Байт_Строка = Строка.Substring(Индекс * 2, 2);

				byte Байт = Convert.ToByte(Байт_Строка, 16);

				Хэш[Индекс] = Байт;
			}




			return Хэш;
		}
	}
}
