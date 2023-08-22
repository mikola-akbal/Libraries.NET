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
		Bool
		{
			/// <summary>
			/// Сериализует Bool
			/// </summary>
			/// 
			/// <remarks>
			/// Байт со значением 0x01 или 0x00
			/// </remarks>
			public
			static
			byte
			В_Байт(bool Значение)
			{
				if (Значение == true)
				{
					return
					(byte)0x01;
				}
				// Значение == false
				else
				{
					return
					(byte)0x00;
				}
			}
		}
	}
}
