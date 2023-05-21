using System;

namespace Криптография
{
	/// <summary>
	/// Хэш SHA256.
	/// Длина хэша - 32 байта.
	/// </summary>
	/// 
	/// <remarks>
	/// Использует пул System.Security.Cryptography.SHA256, ускоряющий получение хэшей
	/// </remarks>
	public
	static
	partial
	class
	SHA256
	{
		/// <summary>
		/// Длина хэша SHA256 в байтах
		/// </summary>
		public
		const
		int
		Длина = 32;
	}
}
