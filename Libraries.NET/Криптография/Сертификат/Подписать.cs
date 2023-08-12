using System.Security.Cryptography;




namespace Криптография
{
	public
	partial
	class
	Сертификат
	{
		/// <summary>
		/// Подписывает Сертификат.
		/// 
		/// Устанавливает Открытые_Ключи равными открытым ключам RSA_Ключей.
		/// Устанавливает Подпись.
		/// </summary>
		/// 
		/// <param name="RSA_Ключи">
		/// Полный набор RSA ключей (открытые и закрытые), которыми подписывается Сертификат
		/// </param>
		/// 
		/// <returns>
		/// Сертификат в виде массива байтов
		/// </returns>
		public
		byte[]
		Подписать(RSAParameters RSA_Ключи)
		{
			Открытые_Ключи =
			new RSAParameters()
			{
				Exponent = RSA_Ключи.Exponent,
				Modulus = RSA_Ключи.Modulus
			};




			return
			null;
		}
	}
}
