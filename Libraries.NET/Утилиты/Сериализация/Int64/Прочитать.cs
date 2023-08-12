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
		Int64
		{
			/// <summary>
			/// Десериализует Int64.
			/// Передвигает Смещение на количество прочитанных байт.
			/// </summary>
			public
			static
			System.Int64
			Прочитать
			(
				byte[] Массив_Байтов,
				ref System.Int32 Смещение
			)
			{
				System.Int64
				Значение =
				BitConverter.ToInt64
				(
					value:			Массив_Байтов,
					startIndex:		Смещение
				);




				Смещение += sizeof(System.Int64);




				return
				Значение;
			}
		}
	}
}
