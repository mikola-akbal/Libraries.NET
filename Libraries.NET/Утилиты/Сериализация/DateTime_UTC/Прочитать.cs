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
			DateTime
			Прочитать
			(
				byte[] Массив_Байтов,
				ref Int32 Смещение
			)
			{
				Int64
				Тики =
				BitConverter.ToInt64
				(
					value:			Массив_Байтов,
					startIndex:		Смещение
				);




				Смещение += sizeof(Int64);




				var
				DateTime_UTC =
				new DateTime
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
