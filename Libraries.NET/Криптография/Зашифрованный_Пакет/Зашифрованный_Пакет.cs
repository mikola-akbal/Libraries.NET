using Утилиты;




namespace
Криптография
{
	/// <summary>
	/// Зашифрованный Пакет
	/// </summary>
	/// 
	/// <remarks>
	///	using (var Шифратор_Дешифратор = new Зашифрованный_Пакет("SHA512", Пароль))
	///	{
	///		byte[] Сообщение_В_Зашифрованном_Пакете = Шифратор_Дешифратор.Зашифровать(Сообщение);
	///		
	///		byte[] Дешифрованное_Сообщение = Шифратор_Дешифратор.Дешифровать(Сообщение_В_Зашифрованном_Пакете);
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
		/// Хэш, используемый для проверки целостности пакета, - "SHA256" или "SHA512"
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

			if (Хэш.Равна_Игнорируя_Регистр("SHA256") == false &&
				Хэш.Равна_Игнорируя_Регистр("SHA512") == false)
			{
				throw
				new
				ArgumentException($"Неизвестный Хэш: {Хэш}");
			}

			if (Ключ == null)
			{
				throw
				new
				ArgumentNullException("Ключ == null");
			}




			this.Хэш =
			Хэш.ToUpper();




			AES256_Random_Delta =
			new AES256_Random_Delta(Ключ);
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

			if (Хэш.Равна_Игнорируя_Регистр("SHA256") == false &&
				Хэш.Равна_Игнорируя_Регистр("SHA512") == false)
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




			this.Хэш =
			Хэш.ToUpper();




			byte[]
			Ключ =
			Пароль_В_Ключ(Пароль);




			AES256_Random_Delta =
			new AES256_Random_Delta(Ключ);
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
