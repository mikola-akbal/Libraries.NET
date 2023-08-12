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
		UInt64
		{
			/// <summary>
			/// Возвращает сериализацию UInt64
			/// </summary>
			public
			static
			byte[]
			В_Массив_Байтов(System.UInt64 Значение)
			{
				byte[]
				Байты =
				BitConverter.GetBytes((System.UInt64)Значение);




				return
				Байты;
			}
		}
	}
}
