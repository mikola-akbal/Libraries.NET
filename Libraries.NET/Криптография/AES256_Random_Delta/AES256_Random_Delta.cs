using System;
using System.Security.Cryptography;




namespace Криптография
{
	/// <summary>
	/// Шифрование AES256 Random Delta.
	/// Длина ключа - 32 байта.
	/// Сцепление блоков - Random Delta.
	/// Длина шифруемых и дешифруемых данных должна быть кратна 16 байтам.
	/// </summary>
	/// 
	/// <example>
	/// using (var AES256_Random_Delta = new AES256_Random_Delta())
	///	{
	///		// Устанавливаем ключ шифрования
	///		AES256_Random_Delta.Ключ = Ключ;
	///		
	///		using (var Шифратор = AES256_Random_Delta.Создать_Шифратор())
	///		{
	///			Шифратор.Encrypt(Initial_Дельта_Сообщение);
	///		}
	///		
	///		using (var Дешифратор = AES256_Random_Delta.Создать_Дешифратор())
	///		{
	///			Дешифратор.Decrypt(Initial_Дельта_Сообщение);
	///		}
	///	}
	/// </example>
	public
	partial
	class
	AES256_Random_Delta : IDisposable
	{
		/// <summary>
		/// Длина вектора инициализации в байтах
		/// </summary>
		public const int Длина_Initial = 16;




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
		private readonly System.Security.Cryptography.Aes Aes;




		/// <summary>
		/// Создаёт AES256_Random_Delta
		/// </summary>
		public AES256_Random_Delta()
		{
			// Создаём системный AES
			Aes = Aes.Create();




			// Используем режим сцепления Random Delta, который реализуем на основе ECB - Electronic Code Book.
			// 
			// ECB сам по себе криптографически очень слаб - он шифрует каждый блок независимо от других.
			// Но он даёт нам возможность реализовать на его основе криптографически сильный Random Delta.
			Aes.Mode = CipherMode.ECB;




			// Дополнение не используем
			// Шифруются только целые блоки
			Aes.Padding = PaddingMode.None;




			// Ключ шифрования устанавливается в конкретных приложениях -
			// может переустанавливаться, объект AES256_Random_Delta может быть Reusable
		}




		/// <summary>
		/// Создаёт Шифратор AES256 Random Delta
		/// </summary>
		public Шифратор Создать_Шифратор()
		{
			// Создаём шифратор ICryptoTransform - на основании Aes,
			// в нём всегда режим ECB и отсутствие дополнения, а ключ может меняться
			ICryptoTransform Encryptor = Aes.CreateEncryptor();

			var Шифратор = new Шифратор(Encryptor);

			return Шифратор;
		}




		/// <summary>
		/// Создаёт Дешифратор AES256 Random Delta
		/// </summary>
		public Дешифратор Создать_Дешифратор()
		{
			// Создаём дешифратор ICryptoTransform - на основании Aes,
			// в нём всегда режим ECB и отсутствие дополнения, а ключ может менятся
			ICryptoTransform Decryptor = Aes.CreateDecryptor();

			var Дешифратор = new Дешифратор(Decryptor);

			return Дешифратор;
		}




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

				Aes.Dispose();
			}

			/* Освобождаем неуправляемые ресурсы */

			Disposed = true;
		}
	}
}
