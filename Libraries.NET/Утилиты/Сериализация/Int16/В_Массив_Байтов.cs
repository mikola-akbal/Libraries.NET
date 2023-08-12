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
		Int16
		{
			/// <summary>
			/// Возвращает сериализацию Int16
			/// </summary>
			public
			static
			byte[]
			В_Массив_Байтов(System.Int16 Значение)
			{
				byte[]
				Байты =
				BitConverter.GetBytes((System.Int16)Значение);




				return
				Байты;
			}
		}
	}
}
