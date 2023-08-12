using System.Security.Cryptography;




namespace Криптография
{
	public
	partial
	class
	Сертификат
	{
		private
		static
		partial
		class
		Сериализация
		{
			public
			static
			partial
			class
			Открытые_Ключи
			{
				/// <summary>
				/// Десериализует Открытые Ключи.
				/// Передвигает Смещение на количество прочитанных байт.
				/// </summary>
				public
				static
				RSAParameters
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




					var
					RSAParameters =
					new RSAParameters()
					{
						Exponent = Exponent,
						Modulus = Modulus,
					};




					return
					RSAParameters;
				}
			}
		}
	}
}
