namespace Утилиты
{
	public
	static
	partial
	class
	Расширение_String
	{
		/// <summary>
		/// Возвращает bool - равна ли текущая строка указанной, игнорируя регистр
		/// </summary>
		public
		static
		bool
		Равна_Игнорируя_Регистр
		(
			this String Эта,
			string Сравниваемая
		)
		{
			if (Сравниваемая == null)
			{
				throw
				new
				ArgumentNullException("Сравниваемая == null");
			}




			return
			Эта.Equals
			(
				value:				Сравниваемая,
				comparisonType:		StringComparison.InvariantCultureIgnoreCase
			);
		}
	}
}
