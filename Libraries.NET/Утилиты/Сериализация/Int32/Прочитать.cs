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
		Int32
		{
			/// <summary>
			/// Десериализует Int32.
			/// Передвигает Смещение на количество прочитанных байт.
			/// </summary>
			public
			static
			System.Int32
			Прочитать
			(
				byte[] Массив_Байтов,
				ref System.Int32 Смещение
			)
			{
				System.Int32
				Значение =
				BitConverter.ToInt32
				(
					value:			Массив_Байтов,
					startIndex:		Смещение
				);




				Смещение += sizeof(System.Int32);




				return
				Значение;
			}
		}
	}
}
