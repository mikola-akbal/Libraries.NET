using System;

namespace Криптография
{
	/// <summary>
	/// Хэш RIPEMD160.
	/// Длина хэша - 20 байт.
	/// </summary>
	/// 
	/// <remarks>
	/// Использует пул System.Security.Cryptography.RIPEMD160, ускоряющий получение хэшей
	/// </remarks>
	public
	static
	partial
	class
	RIPEMD160
	{
		/// <summary>
		/// Длина хэша RIPEMD160 в байтах
		/// </summary>
		public
		const
		int
		Длина = 20;
	}
}
