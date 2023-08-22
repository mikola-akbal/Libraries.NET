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
		Single
		{
			/// <summary>
			/// Возвращает сериализацию Single
			/// </summary>
			public
			static
			byte[]
			В_Массив_Байтов(System.Single Значение)
			{
				byte[]
				Байты =
				BitConverter.GetBytes((System.Single)Значение);




				return
				Байты;
			}
		}
	}
}
