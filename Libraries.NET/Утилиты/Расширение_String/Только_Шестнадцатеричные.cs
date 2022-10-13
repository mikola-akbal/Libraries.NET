using System;

namespace Утилиты
{
	public static partial class Расширение_String
	{
		/// <summary>
		/// Отвечает на вопрос: "Содержит ли Строка только шестнадцатеричные цифры?"
		/// </summary>
		public static bool Только_Шестнадцатеричные(this String String)
		{
			foreach (char Символ in String)
			{
				bool Шестнадцатеричный = false;




				// Если это цифра
				if (Символ >= '0' && Символ <= '9')
				{
					Шестнадцатеричный = true;
				}
				// Если это маленькая латинская a...f
				else if (Символ >= 'a' && Символ <= 'f')
				{
					Шестнадцатеричный = true;
				}
				// Если это большая латинская A...F
				else if (Символ >= 'A' && Символ <= 'F')
				{
					Шестнадцатеричный = true;
				}




				if (!Шестнадцатеричный)
				{
					return false;
				}
			}




			return true;
		}
	}
}
