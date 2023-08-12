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
		Int32
		{
			/// <summary>
			/// Возвращает сериализацию Int32
			/// </summary>
			public
			static
			byte[]
			В_Массив_Байтов(System.Int32 Значение)
			{
				byte[]
				Байты =
				BitConverter.GetBytes((System.Int32)Значение);




				return
				Байты;
			}
		}
	}
}
