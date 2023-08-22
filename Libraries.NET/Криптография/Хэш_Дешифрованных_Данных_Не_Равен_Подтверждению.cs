using System.Security.Cryptography;




namespace
Криптография
{
	/// <summary>
	/// Хэш дешифрованных данных не равен подтверждению
	/// </summary>
	public
	class
	Хэш_Дешифрованных_Данных_Не_Равен_Подтверждению : CryptographicException
	{
		public
		Хэш_Дешифрованных_Данных_Не_Равен_Подтверждению() : base("Хэш дешифрованных данных не равен подтверждению")
		{

		}
	}
}
