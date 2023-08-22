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
		UInt16
		{
			/// <summary>
			/// Десериализует UInt16.
			/// Передвигает Смещение на количество прочитанных байт.
			/// </summary>
			public
			static
			System.UInt16
			Прочитать
			(
				byte[] Массив_Байтов,
				ref System.Int32 Смещение
			)
			{
				System.UInt16
				Значение =
				BitConverter.ToUInt16
				(
					value:			Массив_Байтов,
					startIndex:		Смещение
				);




				Смещение += sizeof(System.UInt16);




				return
				Значение;
			}
		}
	}
}
