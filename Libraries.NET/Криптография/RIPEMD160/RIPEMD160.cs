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
	public partial class RIPEMD160 : IDisposable
	{
		/// <summary>
		/// Длина хэша RIPEMD160 в байтах
		/// </summary>
		public const int Длина_Хэша = 20;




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

				System.Security.Cryptography.RIPEMD160 RIPEMD160;

				while (Пул.Выдать(out RIPEMD160))
				{
					RIPEMD160.Dispose();
				}
			}

			/* Освобождаем неуправляемые ресурсы */

			Disposed = true;
		}
	}
}
