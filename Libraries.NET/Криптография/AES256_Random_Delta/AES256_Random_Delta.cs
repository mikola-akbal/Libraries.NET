using System;
using System.Security.Cryptography;




namespace Криптография
{
	/// <summary>
	/// Шифрование AES256 Random Delta.
	/// Длина ключа - 32 байта.
	/// Сцепление блоков - Random Delta.
	/// </summary>
	/// 
	/// <example>
	///	using (var AES256_Random_Delta = new AES256_Random_Delta())
	///	{
	///		// Устанавливаем ключ шифрования
	///		AES256_Random_Delta.Ключ = Ключ;
	///		
	///		AES256_Random_Delta.Зашифровать_Без_Дополнения(Начало_Дельта_Сообщение);
	///		
	///		AES256_Random_Delta.Дешифровать_Без_Дополнения(Начало_Дельта_Сообщение);
	///	}
	/// </example>
	public
	partial
	class
	AES256_Random_Delta : IDisposable
	{
		/// <summary>
		/// Длина начала в байтах
		/// </summary>
		public const int Длина_Начала = 16;




		/// <summary>
		/// Длина тени в байтах
		/// </summary>
		public const int Длина_Тени = 16;




		/// <summary>
		/// Длина дельты в байтах
		/// </summary>
		public const int Длина_Дельты = 16;




		/// <summary>
		/// Длина ключа шифрования в байтах
		/// </summary>
		public const int Длина_Ключа = 32;




		/// <summary>
		/// Длина блока шифрования AES в байтах
		/// </summary>
		public const int Длина_Блока = 16;




		/// <summary>
		/// Системный Aes
		/// </summary>
		/// 
		/// <remarks>
		/// Провайдер криптографического сервиса (CSP) должен использовать
		/// криптопроцессор (HSM - Harware Security Module), если он присутствует в системе.
		/// На Сервере Azure он, скорее всего, присутствует, и вычисления будут быстрыми.
		/// </remarks>
		private
		readonly
		System.Security.Cryptography.Aes
		Aes;




		/// <summary>
		/// Создаёт AES256_Random_Delta
		/// </summary>
		public
		AES256_Random_Delta()
		{
			// Создаём системный AES
			Aes = Aes.Create();




			// Используем режим сцепления Random Delta, который реализуем на основе ECB - Electronic Code Book.
			// 
			// Сам ECB криптографически очень слаб - он шифрует каждый блок независимо от других.
			// Реализуем с его помощью криптографически сильный Random Delta.
			Aes.Mode = CipherMode.ECB;




			// Встроенное дополнение не используем
			Aes.Padding = PaddingMode.None;




			// Ключ шифрования устанавливается при использовании и может переустанавливаться
		}




		/// <summary>
		/// Освобождает управляемые и неуправляемые ресурсы
		/// </summary>
		public
		void
		Dispose()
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
		protected
		virtual
		void
		Dispose(bool Disposing)
		{
			if (Disposed)
			{
				return;
			}

			if (Disposing)
			{
				/* Освобождаем управляемые ресурсы */

				Aes.Dispose();
			}

			/* Освобождаем неуправляемые ресурсы */

			Disposed = true;
		}
	}
}
