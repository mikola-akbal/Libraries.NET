using Утилиты;




namespace Криптография
{
	public
	partial
	class
	Сертификат
	{
		private
		static
		partial
		class
		Сериализация
		{
			public
			static
			partial
			class
			Атрибуты
			{
				/// <summary>
				/// Сериализует Атрибуты
				/// </summary>
				public
				static
				Дерево_Байтов
				В_Дерево_Байтов(Dictionary<string, object> Атрибуты)
				{
					if (Атрибуты == null)
					{
						throw
						new
						ArgumentNullException("Атрибуты == null");
					}




					var
					Дерево_Байтов =
					new Дерево_Байтов
					(
						Начальная_Ёмкость: 1					// Int32, больший или равный нулю, содержащий количество Атрибутов
										 + Атрибуты.Count		// Атрибуты
					);




					Дерево_Байтов.Добавить_В_Конец(Утилиты.Сериализация.Int32_Больший_Или_Равный_Нулю.В_Массив_Байтов(Атрибуты.Count));




					var
					Имена_Атрибутов =
					Атрибуты.Keys.ToList();




					return
					Дерево_Байтов;
				}
			}
		}
	}
}
