namespace Утилиты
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
		DateTime_UTC
		{
			/// <summary>
			/// Десериализует DateTime UTC.
			/// Передвигает Смещение на количество прочитанных байт.
			/// </summary>
			/// 
			/// <remarks>
			/// 8 байт, представляющие Int64 с числом тиков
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
				System.Int64
				Тики =
				BitConverter.ToInt64
				(
					value:			Массив_Байтов,
					startIndex:		Смещение
				);




				Смещение += sizeof(System.Int64);




				var
				DateTime_UTC =
				new System.DateTime
				(
					ticks:		Тики,
					kind:		DateTimeKind.Utc
				);




				return
				DateTime_UTC;
			}
		}
	}
}
