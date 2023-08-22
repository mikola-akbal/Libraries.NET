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
		Подпись_
		{
			/// <summary>
			/// Сериализует Подпись
			/// </summary>
			public
			Дерево_Байтов
			В_Дерево_Байтов()
			{
				if (Тело == null)
				{
					throw
					new
					Exception("Тело == null");
				}




				return
				Утилиты.Сериализация.Массив_Байтов_Не_Равный_Null.В_Дерево_Байтов(Тело);
			}
		}
	}
}
