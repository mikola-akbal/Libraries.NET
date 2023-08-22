namespace
Утилиты
{
	public
	static
	partial
	class
	Сериализация
	{
		public
		static
		partial
		class
		DateTime
		{
			/// <summary>
			/// Сериализует DateTime
			/// </summary>
			/// 
			/// <remarks>
			/// 1 байт с видом времени.
			/// 8 байт с числом тиков.
			/// </remarks>
			public
			static
			Дерево_Байтов
			В_Дерево_Байтов(System.DateTime DateTime)
			{
				var
				Дерево_Байтов =
				new
				Дерево_Байтов
				(
					Начальная_Ёмкость: 1        // Вид времени
									 + 1        // Тики
				);




				Вид
				Вид;




				switch (DateTime.Kind)
				{
					case DateTimeKind.Unspecified:
						{
							Вид = Вид.Unspecified;

							break;
						}

					case DateTimeKind.Utc:
						{
							Вид = Вид.Utc;

							break;
						}

					case DateTimeKind.Local:
						{
							Вид = Вид.Local;

							break;
						}

					default:
						{
							throw
							new
							Exception($"Неизвестный DateTime.Kind: {DateTime.Kind}");
						}
				}




				Дерево_Байтов.Добавить_В_Конец((byte)Вид);




				Дерево_Байтов.Добавить_В_Конец(Утилиты.Сериализация.Int64.В_Массив_Байтов(DateTime.Ticks));




				return
				Дерево_Байтов;
			}
		}
	}
}
