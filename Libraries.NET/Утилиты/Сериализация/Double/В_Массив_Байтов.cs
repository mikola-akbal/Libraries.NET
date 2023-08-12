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
		Double
		{
			/// <summary>
			/// Возвращает сериализацию Double
			/// </summary>
			public
			static
			byte[]
			В_Массив_Байтов(System.Double Значение)
			{
				byte[]
				Байты =
				BitConverter.GetBytes((System.Double)Значение);




				return
				Байты;
			}
		}
	}
}
