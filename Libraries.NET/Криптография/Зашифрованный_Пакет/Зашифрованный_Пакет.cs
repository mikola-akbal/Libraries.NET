using System;
using System.Text;




namespace Криптография
{
	/// <summary>
	/// Зашифрованный Пакет
	/// </summary>
	/// 
	/// <remarks>
	///	using (var Шифратор_И_Дешифратор = new Зашифрованный_Пакет("SHA512", Пароль))
	///	{
	///		byte[] Сообщение_В_Зашифрованном_Пакете = Шифратор_И_Дешифратор.Зашифровать(Сообщение);
	///		
	///		byte[] Дешифрованное_Сообщение = Шифратор_И_Дешифратор.Дешифровать(Сообщение_В_Зашифрованном_Пакете);
	///	}
	/// </remarks>
	public
	partial
	class
	Зашифрованный_Пакет : IDisposable
	{
		/// <summary>
		/// AES256 Random Delta
		/// </summary>
		private
		readonly
		AES256_Random_Delta
		AES256_Random_Delta;




		/// <summary>
		/// Используемый Хэш - "SHA256" или "SHA512"
		/// </summary>
		private
		readonly
		string
		Хэш;




		/// <summary>
		/// Создаёт Зашифрованный Пакет, используя 32-байтный ключ AES
		/// </summary>
		/// 
		/// <param name="Хэш">Используемый Хэш - "SHA256" или "SHA512"</param>
		/// <param name="Ключ">Ключ шифрования/дешифрования AES, 32 байта</param>
		public
		Зашифрованный_Пакет
		(
			string Хэш,
			byte[] Ключ
		)
		{
			if (Хэш == null)
			{
				throw
				new
				ArgumentNullException("Хэш == null");
			}

			if (Хэш != "SHA256" &&
				Хэш != "SHA512")
			{
				throw
				new
				ArgumentException($"Неизвестный Хэш: {Хэш}");
			}

			if (Ключ == null)
			{
				throw
				new
				ArgumentNullException("Ключ не может быть равен null");
			}




			this.Хэш = Хэш;

			AES256_Random_Delta = new AES256_Random_Delta(Ключ);
		}




		/// <summary>
		/// Создаёт Зашифрованный Пакет, используя Пароль
		/// </summary>
		/// 
		/// <param name="Хэш">Используемый Хэш - "SHA256" или "SHA512"</param>
		/// <param name="Пароль">Пароль шифрования/дешифрования, произвольная строка</param>
		public
		Зашифрованный_Пакет
		(
			string Хэш,
			string Пароль
		)
		{
			if (Хэш == null)
			{
				throw
				new
				ArgumentNullException("Хэш == null");
			}

			if (Хэш != "SHA256" &&
				Хэш != "SHA512")
			{
				throw
				new
				ArgumentException($"Неизвестный Хэш: {Хэш}");
			}

			if (Пароль == null)
			{
				throw
				new
				ArgumentNullException("Пароль == null");
			}




			this.Хэш = Хэш;

			byte[] Ключ = Пароль_В_Ключ(Пароль);

			AES256_Random_Delta = new AES256_Random_Delta(Ключ);
		}




		/// <summary>
		/// Создаёт из Пароля Ключ шифрования длиной 32 байта
		/// </summary>
		/// 
		/// <remarks>
		/// 1) Берёт байты Пароля в кодировке Unicode;
		/// 2) Вычисляет 64-байтный хэш SHA512 этого массива;
		/// 3) При-XOR-ивает вторую половину хэша к первой;
		/// 4) Возвращает первую половину хэша.
		/// </remarks>
		private
		static
		byte[]
		Пароль_В_Ключ(string Пароль)
		{
			if (Пароль == null)
			{
				throw
				new
				ArgumentNullException("Пароль не может быть равен null");
			}




			/* Генерируем из Пароля Ключ шифрования */

			// Берём 64-байтный хэш SHA512
			byte[] Хэш_SHA512 = SHA512.Вычислить_Хэш(Encoding.Unicode.GetBytes(Пароль));

			// Вторую половину хэша при-XOR-иваем к первой
			unsafe
			{
				fixed (byte * Указатель_На_Хэш_SHA512 = Хэш_SHA512)
				{
					for (int Индекс = 0; Индекс < 4; Индекс++)
					{
						*((UInt64 *)Указатель_На_Хэш_SHA512 + Индекс) ^= *((UInt64 *)Указатель_На_Хэш_SHA512 + Индекс + 4);
					}
				}
			}

			// Первую половину хэша считаем ключом шифрования AES256

			byte[] Ключ = new byte[AES256_Random_Delta.Ключ.Длина];

			Array.Copy(Хэш_SHA512, 0, Ключ, 0, AES256_Random_Delta.Ключ.Длина);




			return
			Ключ;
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

				AES256_Random_Delta.Dispose();
			}

			/* Освобождаем неуправляемые ресурсы */

			Disposed = true;
		}
	}
}
