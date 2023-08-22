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
		Int64
		{
			/// <summary>
			/// Возвращает сериализацию Int64
			/// </summary>
			public
			static
			byte[]
			В_Массив_Байтов(System.Int64 Значение)
			{
				byte[]
				Байты =
				BitConverter.GetBytes((System.Int64)Значение);




				return
				Байты;
			}
		}
	}
}
