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
		UInt64
		{
			/// <summary>
			/// Десериализует UInt64.
			/// Передвигает Смещение на количество прочитанных байт.
			/// </summary>
			public
			static
			System.UInt64
			Прочитать
			(
				byte[] Массив_Байтов,
				ref System.Int32 Смещение
			)
			{
				System.UInt64
				Значение =
				BitConverter.ToUInt64
				(
					value:			Массив_Байтов,
					startIndex:		Смещение
				);




				Смещение += sizeof(System.UInt64);




				return
				Значение;
			}
		}
	}
}
