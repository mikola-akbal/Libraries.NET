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
		UInt32
		{
			/// <summary>
			/// Десериализует UInt32.
			/// Передвигает Смещение на количество прочитанных байт.
			/// </summary>
			public
			static
			System.UInt32
			Прочитать
			(
				byte[] Массив_Байтов,
				ref System.Int32 Смещение
			)
			{
				System.UInt32
				Значение =
				BitConverter.ToUInt32
				(
					value:			Массив_Байтов,
					startIndex:		Смещение
				);




				Смещение += sizeof(System.UInt32);




				return
				Значение;
			}
		}
	}
}
