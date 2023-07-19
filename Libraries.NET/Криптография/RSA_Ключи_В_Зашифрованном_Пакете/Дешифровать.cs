using System.Security.Cryptography;




namespace Криптография
{
	public
	static
	partial
	class
	RSA_Ключи_В_Зашифрованном_Пакете
	{
		/// <summary>
		/// Дешифрует RSA Ключи из Зашифрованного Пакета
		/// </summary>
		/// 
		/// <param name="RSA_Ключи_В_Зашифрованном_Пакете">Зашифрованный Пакет, содержащий RSA Ключи</param>
		/// <param name="Пароль">Пароль Зашифрованного Пакета</param>
		/// 
		/// <returns>Дешифрованные RSA Ключи</returns>
		public
		static
		RSAParameters
		Дешифровать
		(
			byte[] RSA_Ключи_В_Зашифрованном_Пакете,
			string Пароль
		)
		{
			if (RSA_Ключи_В_Зашифрованном_Пакете == null)
			{
				throw
				new
				ArgumentNullException("RSA_Ключи_В_Зашифрованном_Пакете == null");
			}

			if (Пароль == null)
			{
				throw
				new
				ArgumentNullException("Пароль == null");
			}




			byte[]
			Массив;




			using
			(
				var
				Дешифратор =
				new Зашифрованный_Пакет
				(
					Хэш:		"SHA512",
					Пароль:		Пароль
				)
			)
			{
				Массив =
				Дешифратор.Дешифровать(RSA_Ключи_В_Зашифрованном_Пакете);
			}




			var
			RSAParameters =
			new RSAParameters();




			Int32
			Смещение = 0;




			RSAParameters.Exponent =
			Массив_Байтов.Прочитать(Массив, ref Смещение);

			RSAParameters.Modulus =
			Массив_Байтов.Прочитать(Массив, ref Смещение);

			RSAParameters.D =
			Массив_Байтов.Прочитать(Массив, ref Смещение);

			RSAParameters.DP =
			Массив_Байтов.Прочитать(Массив, ref Смещение);

			RSAParameters.DQ =
			Массив_Байтов.Прочитать(Массив, ref Смещение);

			RSAParameters.InverseQ =
			Массив_Байтов.Прочитать(Массив, ref Смещение);

			RSAParameters.P =
			Массив_Байтов.Прочитать(Массив, ref Смещение);

			RSAParameters.Q =
			Массив_Байтов.Прочитать(Массив, ref Смещение);




			// Смещение должно указывать точно на границу массива

			if (Смещение != Массив.Length)
			{
				throw
				new
				Exception($"Смещение ({Смещение}) != Массив.Length ({Массив.Length})");
			}




			return
			RSAParameters;
		}
	}
}
