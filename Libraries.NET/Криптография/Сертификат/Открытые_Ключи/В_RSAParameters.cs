using System.Security.Cryptography;




namespace
Криптография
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
			/// Возвращает RSAParameters, сформированные из Открытых Ключей
			/// </summary>
			public
			RSAParameters
			В_RSAParameters()
			{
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
				new
				RSAParameters()
				{
					Exponent = Exponent,
					Modulus = Modulus
				};
			}
		}
	}
}
