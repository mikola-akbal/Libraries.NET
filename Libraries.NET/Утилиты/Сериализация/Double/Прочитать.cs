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
		Double
		{
			/// <summary>
			/// Десериализует Double.
			/// Передвигает Смещение на количество прочитанных байт.
			/// </summary>
			public
			static
			System.Double
			Прочитать
			(
				byte[] Массив_Байтов,
				ref System.Int32 Смещение
			)
			{
				System.Double
				Значение =
				BitConverter.ToDouble
				(
					value:			Массив_Байтов,
					startIndex:		Смещение
				);




				Смещение += sizeof(System.Double);




				return
				Значение;
			}
		}
	}
}
