namespace Утилиты
{
	public
	static
	partial
	class
	Расширение_String
	{
		/// <summary>
		/// Возвращает bool - содержит ли текущая строка указанную подстроку, игнорируя регистр
		/// </summary>
		public
		static
		bool
		Содержит_Игнорируя_Регистр
		(
			this String String,
			string Подстрока
		)
		{
			return
			String.Содержит
			(
				Подстрока:				Подстрока,
				Правила_Сравнения:		StringComparison.InvariantCultureIgnoreCase
			);
		}
	}
}
