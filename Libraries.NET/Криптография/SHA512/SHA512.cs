using System;

namespace Криптография
{
	/// <summary>
	/// Хэш SHA2-512.
	/// Длина хэша - 64 байта.
	/// </summary>
	/// 
	/// <remarks>
	/// Использует пул System.Security.Cryptography.SHA512, ускоряющий получение хэшей
	/// </remarks>
	public partial class SHA512 : IDisposable
	{
		/// <summary>
		/// Длина хэша SHA512 в байтах
		/// </summary>
		public const int Длина_Хэша = 64;




		/// <summary>
		/// Освобождает управляемые и неуправляемые ресурсы
		/// </summary>
		public void Dispose()
		{
			// Освобождаем управляемые и неуправляемые ресурсы
			Dispose(true);

			// Подавляем вызов финализатора сборщиком мусора для этого объекта
			// Если финализатора нет, вызов не имеет эффекта
			GC.SuppressFinalize(this);
		}

		private bool Disposed = false;

		// Если Disposing равно true, вызов произведён из Dispose()
		// Если Disposing равно false, вызов произведён из финализатора
		protected virtual void Dispose(bool Disposing)
		{
			if (Disposed)
			{
				return;
			}

			if (Disposing)
			{
				/* Освобождаем управляемые ресурсы */

				System.Security.Cryptography.SHA512 SHA512;

				while (Пул.Выдать(out SHA512))
				{
					SHA512.Dispose();
				}
			}

			/* Освобождаем неуправляемые ресурсы */

			Disposed = true;
		}
	}
}
