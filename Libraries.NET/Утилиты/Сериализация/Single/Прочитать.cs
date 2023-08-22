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
		Single
		{
			/// <summary>
			/// Десериализует Single.
			/// Передвигает Смещение на количество прочитанных байт.
			/// </summary>
			public
			static
			System.Single
			Прочитать
			(
				byte[] Массив_Байтов,
				ref System.Int32 Смещение
			)
			{
				System.Single
				Значение =
				BitConverter.ToSingle
				(
					value:			Массив_Байтов,
					startIndex:		Смещение
				);




				Смещение += sizeof(System.Single);




				return
				Значение;
			}
		}
	}
}
