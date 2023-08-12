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
		Bool
		{
			/// <summary>
			/// Сериализует Bool
			/// </summary>
			/// 
			/// <remarks>
			/// Массив, содержащий один байт со значением 0x01 или 0x00
			/// </remarks>
			public
			static
			byte[]
			В_Массив_Байтов(bool Значение)
			{
				byte[]
				Массив_Байтов =
				new byte[1];




				if (Значение == true)
				{
					Массив_Байтов[0] = 0x01;
				}
				// Значение == false
				else
				{
					Массив_Байтов[0] = 0x00;
				}




				return
				Массив_Байтов;
			}
		}
	}
}
