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
		public static string В_Строку(this byte[] Массив, bool Точка_Между_Байтами = true, bool Регистр = false)
		{
			return Байтовый_Массив.В_Строку(Массив, Точка_Между_Байтами, Регистр);
		}
	}
}
