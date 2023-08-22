using System.Security.Cryptography;




namespace
Криптография
{
	/// <summary>
	/// Неправильная подпись
	/// </summary>
	public
	class
	Неправильная_Подпись : CryptographicException
	{
		public
		Неправильная_Подпись() : base("Неправильная подпись")
		{

		}




		public
		Неправильная_Подпись(string Сообщение) : base(Сообщение)
		{

		}
	}
}
