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
				/// Десериализует Атрибуты.
				/// Передвигает Смещение на количество прочитанных байт.
				/// </summary>
				/// 
				/// <returns>
				/// Словарь, который всегда не равен null
				/// </returns>
				public
				static
				Dictionary<string, object>
				Прочитать
				(
					byte[] Массив_Байтов,
					ref Int32 Смещение
				)
				{
					Int32
					Количество =
					Утилиты.Сериализация.Int32_Больший_Или_Равный_Нулю.Прочитать
					(
						Массив_Байтов,
						ref Смещение
					);




					var
					Атрибуты =
					new Dictionary<string, object>(capacity: Количество);




					for (Int32 Индекс = 0; Индекс < Количество; Индекс++)
					{
						var
						(Имя, Значение) =
						Сертификат.Сериализация.Атрибут.Прочитать
						(
							Массив_Байтов,
							ref Смещение
						);




						Атрибуты.Add
						(
							key:		Имя,
							value:		Значение
						);
					}




					return
					Атрибуты;
				}
			}
		}
	}
}
