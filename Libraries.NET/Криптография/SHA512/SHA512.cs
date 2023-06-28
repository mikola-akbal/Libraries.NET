using System;




namespace Криптография
{
	/// <summary>
	/// Хэш SHA512.
	/// Длина хэша - 64 байта.
	/// </summary>
	/// 
	/// <remarks>
	/// Использует пул System.Security.Cryptography.SHA512, ускоряющий получение хэшей
	/// </remarks>
	public
	static
	partial
	class
	SHA512
	{
		/// <summary>
		/// Длина хэша SHA512 в байтах
		/// </summary>
		public
		const
		int
		Длина = 64;
	}
}
