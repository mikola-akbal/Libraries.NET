using System;




namespace Криптография
{
	public
	static
	partial
	class
	RIPEMD160
	{
		/// <summary>
		/// Возвращает хэш RIPEMD160, сформированный из шестнадцатеричной строки.
		/// Строка должна иметь длину 40 знаков и содержать только шестнадцатеричные цифры.
		/// </summary>
		public
		static
		byte[]
		Строка_В_Хэш(string Строка)
		{
			if (Строка == null)
			{
				throw
				new
				ArgumentNullException("Строка == null");
			}

			if (Строка.Length != 40)
			{
				throw
				new
				ArgumentOutOfRangeException($"Строка.Length ({Строка.Length}) != 40");
			}




			byte[] Хэш = new byte[Длина];

			for (int Индекс = 0; Индекс < Длина; Индекс++)
			{
				string Байт_Строка = Строка.Substring(Индекс * 2, 2);

				byte Байт = Convert.ToByte(Байт_Строка, 16);

				Хэш[Индекс] = Байт;
			}




			return
			Хэш;
		}
	}
}
