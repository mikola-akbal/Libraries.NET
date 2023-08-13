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
		Открытые_Ключи_
		{
			/// <summary>
			/// Десериализует Открытые Ключи.
			/// Передвигает Смещение на количество прочитанных байт.
			/// </summary>
			public
			static
			Открытые_Ключи_
			Прочитать
			(
				byte[] Массив_Байтов,
				ref Int32 Смещение
			)
			{
				byte[]
				Exponent =
				Утилиты.Сериализация.Массив_Байтов.Прочитать
				(
					Массив_Байтов,
					ref Смещение
				);




				byte[]
				Modulus =
				Утилиты.Сериализация.Массив_Байтов.Прочитать
				(
					Массив_Байтов,
					ref Смещение
				);




				if (Exponent == null)
				{
					throw
					new
					Exception("Exponent == null");
				}

				if (Modulus == null)
				{
					throw
					new
					Exception("Modulus == null");
				}




				return
				new Открытые_Ключи_()
				{
					Exponent = Exponent,
					Modulus = Modulus
				};
			}
		}
	}
}
