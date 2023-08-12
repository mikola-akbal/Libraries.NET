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
		UInt16
		{
			/// <summary>
			/// Возвращает сериализацию UInt16
			/// </summary>
			public
			static
			byte[]
			В_Массив_Байтов(System.UInt16 Значение)
			{
				byte[]
				Байты =
				BitConverter.GetBytes((System.UInt16)Значение);




				return
				Байты;
			}
		}
	}
}
