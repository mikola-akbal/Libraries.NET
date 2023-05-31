using System;
using System.Text;

namespace Утилиты
{
	public
	static
	partial
	class
	Массив_Байтов
	{
		/// <summary>
		/// Возвращает массив байтов в виде строки
		/// </summary>
		/// 
		/// <remarks>
		/// 
		/// </remarks>
		/// 
		/// <param name="Регистр">Регистр шестнадцатеричных цифр: true - большие, false - маленькие</param>
		public
		static
		string
		В_Строку
		(
			byte[] Массив,
			bool Точка_Между_Байтами = true,
			bool Регистр = false
		)
		{
			if (Массив == null)
			{
				throw new ArgumentNullException($"Массив == null");
			}




			string Формат_Байта;

			if (Регистр)
			{
				Формат_Байта = "X2";
			}
			else
			{
				Формат_Байта = "x2";
			}




			var Строитель_Строки = new StringBuilder(3 * Массив.Length); // xx.

			for (int Индекс = 0; Индекс < Массив.Length; Индекс++)
			{
				Строитель_Строки.Append(Массив[Индекс].ToString(Формат_Байта));

				if (Точка_Между_Байтами)
				{
					// Если байт НЕ последний - ставим разделитель байтов
					if (Индекс != Массив.Length - 1)
					{
						Строитель_Строки.Append(".");
					}
				}
			}




			return Строитель_Строки.ToString();
		}
	}
}
