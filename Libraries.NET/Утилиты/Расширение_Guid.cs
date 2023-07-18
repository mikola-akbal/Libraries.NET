namespace Утилиты
{
	/// <summary>
	/// Расширение Guid
	/// </summary>
	public
	static
	class
	Расширение_Guid
	{
		/// <summary>
		/// Возвращает Guid в виде строки в формате N - только шестнадцатеричные цифры в нижнем регистре
		/// </summary>
		/// 
		/// <param name="Регистр">Регистр шестнадцатеричных цифр: true - большие, false - маленькие</param>
		public
		static
		string
		В_Строку
		(
			this Guid Guid,
			bool Регистр = false
		)
		{
			string
			Строка =
			Guid.ToString("N"); // N - это в нижнем регистре




			if (Регистр)
			{
				Строка = Строка.ToUpper();
			}




			return
			Строка;
		}
	}
}
