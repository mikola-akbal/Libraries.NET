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
		Int16
		{
			/// <summary>
			/// Десериализует Int16.
			/// Передвигает Смещение на количество прочитанных байт.
			/// </summary>
			public
			static
			System.Int16
			Прочитать
			(
				byte[] Массив_Байтов,
				ref System.Int32 Смещение
			)
			{
				System.Int16
				Значение =
				BitConverter.ToInt16
				(
					value:			Массив_Байтов,
					startIndex:		Смещение
				);




				Смещение += sizeof(System.Int16);




				return
				Значение;
			}
		}
	}
}
