namespace Криптография
{
	public
	partial
	class
	Сертификат
	{
		public
		partial
		class
		Подпись_
		{
			/// <summary>
			/// Десериализует Подпись.
			/// Передвигает Смещение на количество прочитанных байт.
			/// </summary>
			public
			static
			Подпись_
			Прочитать
			(
				byte[] Массив_Байтов,
				ref Int32 Смещение
			)
			{
				byte[]
				Тело =
				Утилиты.Сериализация.Массив_Байтов.Прочитать
				(
					Массив_Байтов,
					ref Смещение
				);




				if (Тело == null)
				{
					throw
					new
					Exception("Тело == null");
				}




				return
				new Подпись_()
				{
					Тело = Тело
				};
			}
		}
	}
}
