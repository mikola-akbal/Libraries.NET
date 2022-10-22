using System.Text;

namespace Утилиты
{
	/// <summary>
	/// Расширение Байтового Массива
	/// </summary>
	public static partial class Расширение_ByteArray
	{
		/// <summary>
		/// Возвращает Байтовый Массив в виде строки
		/// </summary>
		/// 
		/// <remarks>
		/// 
		/// </remarks>
		/// 
		/// <param name="Регистр">Регистр шестнадцатеричных цифр: true - большие, false - маленькие</param>
		public static string В_Строку(this byte[] Байтовый_Массив, bool Точка_Между_Байтами = true, bool Регистр = false)
		{
			string Формат_Байта;

			if (Регистр)
			{
				Формат_Байта = "X2";
			}
			else
			{
				Формат_Байта = "x2";
			}




			var Строитель_Строки = new StringBuilder(3 * Байтовый_Массив.Length); //xx.

			for (int Индекс = 0; Индекс < Байтовый_Массив.Length; Индекс++)
			{
				Строитель_Строки.Append(Байтовый_Массив[Индекс].ToString(Формат_Байта));

				if (Точка_Между_Байтами)
				{
					// Если  байт НЕ последний - ставим разделитель байтов
					if (Индекс != Байтовый_Массив.Length - 1)
					{
						Строитель_Строки.Append(".");
					}
				}
			}




			return Строитель_Строки.ToString();
		}
	}
}
