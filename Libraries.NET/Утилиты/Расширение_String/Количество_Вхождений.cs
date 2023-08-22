namespace
Утилиты
{
	public
	static
	partial
	class
	Расширение_String
	{
		/// <summary>
		/// Возвращает Количество Вхождений Подстроки в Строку
		/// </summary>
		/// 
		/// <remarks>
		/// Если Подстрока - пустая строка, возвращает количество символов в строке -
		/// так, словно бы, пустая подстрока найдена в каждой позиции
		/// </remarks>
		public
		static
		int
		Количество_Вхождений
		(
			this String String,
			string Подстрока
		)
		{
			if (Подстрока == null)
			{
				throw
				new
				ArgumentNullException("Подстрока == null");
			}




			int
			Количество =
			0;




			int
			Текущий_Индекс =
			0;




			while (true)
			{
				int
				Индекс_Вхождения =
				String.IndexOf
				(
					value:			Подстрока,
					startIndex:		Текущий_Индекс
				);




				if (Индекс_Вхождения == -1)
				{
					break;
				}

				if (Индекс_Вхождения < -1)
				{
					throw
					new
					Exception($"Индекс_Вхождения ({Индекс_Вхождения}) < -1");
				}




				Количество++;

				Текущий_Индекс = Индекс_Вхождения + 1;

				if (Текущий_Индекс >= String.Length)
				{
					break;
				}
			}




			return
			Количество;
		}
	}
}
