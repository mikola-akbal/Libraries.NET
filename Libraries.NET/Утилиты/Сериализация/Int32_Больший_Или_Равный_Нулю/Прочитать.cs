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
		Int32_Больший_Или_Равный_Нулю
		{
			/// <summary>
			/// Десериализует Int32, больший или равный нулю.
			/// Передвигает Смещение на количество прочитанных байт.
			/// </summary>
			/// 
			/// <remarks>
			/// Проверяет корректность значения Int32
			/// </remarks>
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




				if (Значение < 0)
				{
					throw
					new
					Exception($"Значение ({Значение}) < 0");
				}




				return
				Значение;
			}
		}
	}
}
