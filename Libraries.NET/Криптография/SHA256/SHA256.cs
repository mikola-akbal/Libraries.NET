using System;

namespace Криптография
{
	/// <summary>
	/// Хэш SHA2-256.
	/// Длина хэша - 32 байта.
	/// </summary>
	/// 
	/// <remarks>
	/// Использует пул System.Security.Cryptography.SHA256, ускоряющий получение хэшей
	/// </remarks>
	public partial class SHA256 : IDisposable
	{
		/// <summary>
		/// Длина хэша SHA256 в байтах
		/// </summary>
		public const int Длина_Хэша = 32;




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

				System.Security.Cryptography.SHA256 SHA256;

				while (Пул.Выдать(out SHA256))
				{
					SHA256.Dispose();
				}
			}

			/* Освобождаем неуправляемые ресурсы */

			Disposed = true;
		}
	}
}
