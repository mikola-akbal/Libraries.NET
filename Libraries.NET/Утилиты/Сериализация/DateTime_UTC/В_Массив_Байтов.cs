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
		DateTime_UTC
		{
			/// <summary>
			/// Сериализует DateTime UTC
			/// </summary>
			/// 
			/// <remarks>
			/// Проверяет корректность DateTime.Kind.
			/// 
			/// 8 байт, представляющие Int64 с числом тиков.
			/// </remarks>
			public
			static
			byte[]
			В_Массив_Байтов(System.DateTime DateTime_UTC)
			{
				if (DateTime_UTC.Kind != DateTimeKind.Utc)
				{
					throw
					new
					ArgumentException($"DateTime_UTC.Kind ({DateTime_UTC.Kind}) != DateTimeKind.Utc");
				}




				byte[]
				Байты_Тиков =
				BitConverter.GetBytes((System.Int64)DateTime_UTC.Ticks);




				return
				Байты_Тиков;
			}
		}
	}
}
