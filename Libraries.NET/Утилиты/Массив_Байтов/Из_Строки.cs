namespace Утилиты
{
	public
	static
	partial
	class
	Массив_Байтов
	{
		/// <summary>
		/// Возвращает массив байтов, сформированный из строки
		/// </summary>
		/// 
		/// <param name="Строка">Строка, содержащая только шестнадцатеричные цифры</param>
		public
		static
		byte[]
		Из_Строки(string Строка)
		{
			if (Строка == null)
			{
				throw
				new
				ArgumentNullException("Строка == null");
			}

			if (Строка.Length % 2 != 0)
			{
				throw
				new
				ArgumentNullException($"Строка.Length ({Строка.Length}) % 2 != 0");
			}




			int
			Длина =
			Строка.Length / 2;




			byte[]
			Массив =
			new byte[Длина];




			for (int Индекс_Байта = 0; Индекс_Байта < Длина; Индекс_Байта++)
			{
				string
				Байт_В_Виде_Строки =
				Строка.Substring
				(
					startIndex:		Индекс_Байта * 2,
					length:			2
				);




				byte
				Байт =
				Convert.ToByte(Байт_В_Виде_Строки, 16);




				Массив[Индекс_Байта] =
				Байт;
			}




			return
			Массив;
		}
	}
}
