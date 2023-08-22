using Утилиты;




namespace
Криптография
{
	public
	partial
	class
	Сертификат
	{
		public
		partial
		class
		Открытые_Ключи_
		{
			/// <summary>
			/// Сериализует Открытые Ключи
			/// </summary>
			public
			Дерево_Байтов
			В_Дерево_Байтов()
			{
				if (Exponent == null)
				{
					throw
					new
					Exception("Exponent == null");
				}

				if (Modulus == null)
				{
					throw
					new
					Exception("Modulus == null");
				}




				var
				Дерево_Байтов =
				new
				Дерево_Байтов
				(
					Начальная_Ёмкость: 1		// Exponent
									 + 1		// Modulus
				);




				Дерево_Байтов.Добавить_В_Конец(Утилиты.Сериализация.Массив_Байтов_Не_Равный_Null.В_Дерево_Байтов(Exponent));

				Дерево_Байтов.Добавить_В_Конец(Утилиты.Сериализация.Массив_Байтов_Не_Равный_Null.В_Дерево_Байтов(Modulus));




				return
				Дерево_Байтов;
			}
		}
	}
}
