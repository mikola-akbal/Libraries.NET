using System.Security.Cryptography;




namespace Криптография
{
	/// <summary>
	/// Сертификат
	/// </summary>
	/// 
	/// <remarks>
	/// Множество подписанных Атрибутов
	/// </remarks>
	public
	partial
	class
	Сертификат
	{
		/// <summary>
		/// Открытые Ключи
		/// </summary>
		/// 
		/// <remarks>
		/// Открытые ключи (Exponent, Modulus) всегда не равны null
		/// </remarks>
		public
		RSAParameters
		Открытые_Ключи
		{ get; set; } =
		new RSAParameters()
		{
			Exponent = new byte[0],
			Modulus = new byte[0]
		};




		/// <summary>
		/// Словарь Атрибутов, входящих в Сертификат: "Имя Атрибута -> Значение Атрибута"
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равен null
		/// </remarks>
		public
		Dictionary<string, object>
		Атрибуты
		{ get; set; } =
		new Dictionary<string, object>(capacity: 0);




		/// <summary>
		/// Подпись
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равна null
		/// </remarks>
		public
		byte[]
		Подпись
		{ get; set; } =
		new byte[0];
	}
}
