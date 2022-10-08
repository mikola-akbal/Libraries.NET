using System;

namespace Утилиты
{
	/// <summary>
	/// Расширение Guid
	/// </summary>
	public static class Расширение_Guid
	{
		/// <summary>
		/// Возвращает Guid в виде строки в формате N - только шестнадцатеричные цифры в нижнем регистре
		/// </summary>
		public static string В_Строку(this Guid Guid)
		{
			return Guid.ToString("N");
		}
	}
}
