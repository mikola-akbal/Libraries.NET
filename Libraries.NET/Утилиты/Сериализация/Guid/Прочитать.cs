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
			/// Десериализует Guid.
			/// Передвигает Смещение на количество прочитанных байт.
			/// </summary>
			public
			static
			System.Guid
			Прочитать
			(
				byte[] Массив_Байтов,
				ref System.Int32 Смещение
			)
			{
				var
				Guid =
				Преобразователь_Битов.В_Guid
				(
					Буфер:		Массив_Байтов,
					Смещение:	Смещение
				);




				Смещение += 16;




				return
				Guid;
			}
		}
	}
}
