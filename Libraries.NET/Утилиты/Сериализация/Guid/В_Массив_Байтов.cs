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
		Guid
		{
			/// <summary>
			/// Сериализует Guid
			/// </summary>
			public
			static
			byte[]
			В_Массив_Байтов(System.Guid Guid)
			{
				return
				Guid.ToByteArray();
			}
		}
	}
}
