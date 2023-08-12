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
			/// Возвращает сериализацию Int32, большего или равного нулю
			/// </summary>
			/// 
			/// <remarks>
			/// Проверяет корректность значения Int32
			/// </remarks>
			public
			static
			byte[]
			В_Массив_Байтов(System.Int32 Значение)
			{
				if (Значение < 0)
				{
					throw
					new
					ArgumentOutOfRangeException($"Значение ({Значение}) < 0");
				}




				byte[]
				Байты =
				BitConverter.GetBytes((System.Int32)Значение);




				return
				Байты;
			}
		}
	}
}
