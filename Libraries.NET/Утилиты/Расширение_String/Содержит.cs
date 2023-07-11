namespace Утилиты
{
	public
	static
	partial
	class
	Расширение_String
	{
		/// <summary>
		/// Возвращает bool - содержит ли текущая строка указанную подстроку с указанными правилами сравнения
		/// </summary>
		public
		static
		bool
		Содержит
		(
			this String String,
			string Подстрока,
			StringComparison Правила_Сравнения
		)
		{
			if (Подстрока == null)
			{
				throw
				new
				ArgumentNullException("Подстрока == null");
			}




			int
			Индекс_Вхождения =
			String.IndexOf
			(
				value:				Подстрока,
				comparisonType:		Правила_Сравнения
			);




			if (Индекс_Вхождения >= 0)
			{
				return
				true;
			}
			else
			{
				return
				false;
			}
		}
	}
}
