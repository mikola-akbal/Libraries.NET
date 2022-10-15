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
		/// Шестнадцатеричные цифры в нижнем регистре
		/// </remarks>
		public static string В_Строку(this byte[] Байтовый_Массив, bool Точка_Между_Байтами = true)
		{
			var Строитель_Строки = new StringBuilder(3 * Байтовый_Массив.Length); //XX.

			for (int Индекс = 0; Индекс < Байтовый_Массив.Length; Индекс++)
			{
				Строитель_Строки.Append(Байтовый_Массив[Индекс].ToString("x2"));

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
