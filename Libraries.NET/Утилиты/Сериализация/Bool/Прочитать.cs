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
			/// Десериализует Bool.
			/// Передвигает Смещение на количество прочитанных байт.
			/// </summary>
			/// 
			/// <remarks>
			/// Массив, содержащий один байт со значением 0x01 или 0x00
			/// </remarks>
			public
			static
			bool
			Прочитать
			(
				byte[] Массив_Байтов,
				ref Int32 Смещение
			)
			{
				byte
				Значение =
				Массив_Байтов[Смещение];




				Смещение += sizeof(byte);




				if (Значение == 0x01)
				{
					return
					true;
				}
				else if (Значение == 0x00)
				{
					return
					false;
				}
				else
				{
					throw
					new
					ArgumentException($"При десериализации Bool встречено неизвестное значение: {Значение}");
				}
			}
		}
	}
}
