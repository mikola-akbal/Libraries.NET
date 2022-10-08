using System;

namespace Утилиты
{
	/// <summary>
	/// Расширение String
	/// </summary>
	public static partial class Расширение_String
	{
		/// <summary>
		/// Обрезает строку до максимальной длины в знаках Char (String.Length) с учётом суррогатных пар
		/// </summary>
		/// 
		/// <returns>
		/// Обрезанная строка
		/// </returns>
		/// 
		/// <param name="Максимальная_Длина">Максимальная длина возвращаемой строки в знаках Char (String.Length)</param>
		public static string Обрезать(this String String, int Максимальная_Длина)
		{
			if (Максимальная_Длина < 0)
			{
				throw new ArgumentOutOfRangeException($"Максимальная Длина ({Максимальная_Длина}) не может быть меньше нуля");
			}

			if (Максимальная_Длина == 0)
			{
				return "";
			}




			// Если нет нужды обрезать
			if (String.Length <= Максимальная_Длина)
			{
				return String;
			}




			int Длина_Обреза;

			char Последний_Символ = String[Максимальная_Длина - 1];

			// Если это начальный суррогатный символ - режецца суррогатная пара
			if (char.IsHighSurrogate(Последний_Символ))
			{
				Длина_Обреза = Максимальная_Длина - 1;
			}
			// Суррогатная пара не режецца - обрезаем чётко по границе
			else
			{
				Длина_Обреза = Максимальная_Длина;
			}

			string Результат = String.Substring(0, Длина_Обреза);




			return Результат;
		}
	}
}
