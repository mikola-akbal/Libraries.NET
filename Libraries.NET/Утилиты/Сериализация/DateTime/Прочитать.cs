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
			/// Десериализует DateTime.
			/// Передвигает Смещение на количество прочитанных байт.
			/// </summary>
			/// 
			/// <remarks>
			/// 1 байт с видом времени.
			/// 8 байт с числом тиков.
			/// </remarks>
			public
			static
			System.DateTime
			Прочитать
			(
				byte[] Массив_Байтов,
				ref System.Int32 Смещение
			)
			{
				var
				Вид =
				(Вид)
				Массив_Байтов[Смещение];




				Смещение += sizeof(byte);




				DateTimeKind
				Kind;




				switch (Вид)
				{
					case Вид.Unspecified:
						{
							Kind = DateTimeKind.Unspecified;

							break;
						}

					case Вид.Utc:
						{
							Kind = DateTimeKind.Utc;

							break;
						}

					case Вид.Local:
						{
							Kind = DateTimeKind.Local;

							break;
						}

					default:
						{
							throw
							new
							Exception($"Неизвестный Вид времени: {Вид}");
						}
				}




				System.Int64
				Тики =
				Утилиты.Сериализация.Int64.Прочитать
				(
					Массив_Байтов,
					ref Смещение
				);




				var
				DateTime =
				new System.DateTime
				(
					ticks:		Тики,
					kind:		Kind
				);




				return
				DateTime;
			}
		}
	}
}
