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
			/// Возвращает сериализацию UInt32
			/// </summary>
			public
			static
			byte[]
			В_Массив_Байтов(System.UInt32 Значение)
			{
				byte[]
				Байты =
				BitConverter.GetBytes((System.UInt32)Значение);




				return
				Байты;
			}
		}
	}
}
