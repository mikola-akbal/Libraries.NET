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
	///	using (var AES256_Random_Delta = new AES256_Random_Delta(Ключ))
	///	{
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
		/// Начало
		/// </summary>
		public
		static
		class
		Начало
		{
			/// <summary>
			/// Длина Начала в байтах
			/// </summary>
			public
			const
			int
			Длина = 16;
		}




		/// <summary>
		/// Тень
		/// </summary>
		public
		static
		class
		Тень
		{
			/// <summary>
			/// Длина Тени в байтах
			/// </summary>
			public
			const
			int
			Длина = 16;
		}




		/// <summary>
		/// Дельта
		/// </summary>
		public
		static
		class
		Дельта
		{
			/// <summary>
			/// Длина Дельты в байтах
			/// </summary>
			public
			const
			int
			Длина = 16;
		}




		/// <summary>
		/// Ключ шифрования AES256 Random Delta
		/// </summary>
		public
		static
		class
		Ключ
		{
			/// <summary>
			/// Длина Ключа шифрования AES256 Random Delta в байтах
			/// </summary>
			public
			const
			int
			Длина = 32;
		}




		/// <summary>
		/// Блок шифрования AES256 Random Delta
		/// </summary>
		public
		static
		class
		Блок
		{
			/// <summary>
			/// Длина Блока шифрования AES256 Random Delta в байтах
			/// </summary>
			public
			const
			int
			Длина = 16;
		}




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
		/// Создаёт AES256 Random Delta
		/// </summary>
		public
		AES256_Random_Delta(byte[] Ключ)
		{
			if (Ключ == null)
			{
				throw new ArgumentNullException("Ключ == null");
			}

			if (Ключ.Length != AES256_Random_Delta.Ключ.Длина)
			{
				throw new ArgumentOutOfRangeException($"Длина Ключа должна быть равна {AES256_Random_Delta.Ключ.Длина} байтам");
			}




			// Создаём системный AES
			Aes = Aes.Create();




			// Используем режим сцепления Random Delta, который реализуем на основе ECB - Electronic Code Book.
			// 
			// Сам ECB криптографически очень слаб - он шифрует каждый блок независимо от других.
			// Реализуем с его помощью криптографически сильный Random Delta.
			Aes.Mode = CipherMode.ECB;




			// Встроенное дополнение не используем
			Aes.Padding = PaddingMode.None;




			// Устанавливаем ключ шифрования
			Aes.Key = Ключ;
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

		private
		bool
		Disposed = false;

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
