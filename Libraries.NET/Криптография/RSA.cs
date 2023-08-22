using System.Security.Cryptography;




namespace
Криптография
{
	/// <summary>
	/// RSA
	/// </summary>
	public
	class
	RSA : IDisposable
    {
		/// <summary>
		/// Системный RSA
		/// </summary>
		/// 
		/// <remarks>
		/// Провайдер криптографического сервиса (CSP) должен использовать
		/// криптопроцессор (HSM - Harware Security Module), если он присутствует в системе.
		/// На Сервере Azure он, скорее всего, присутствует, и вычисления будут быстрыми.
		/// </remarks>
		private
		readonly
		System.Security.Cryptography.RSA
		Системный_RSA;




		/// <summary>
		/// Максимальная длина шифруемых данных в байтах
		/// </summary>
		/// 
		/// <remarks>
		/// Функции шифрования и дешифрования используют OAEP - Optimal Asymmetric Encryption Padding
		/// https://en.wikipedia.org/wiki/Optimal_asymmetric_encryption_padding
		/// с хэш-функцией SHA256
		/// 
		/// Перед шифрованием с помощью RSA, к шифруемому сообщению
		/// добавляются случайные данные и обратимо смешиваются
		/// с шифрумым сообщением с помощью хэш-функции и XOR
		/// 
		/// Это накладывает ограничение на максимальную длину шифруемых данных
		/// В чистом RSA длина шифруемых данных не может быть больше длины Модуля
		/// В OAEP из длины Модуля нужно вычесть(2 + 2 * Длина_Хэша) байт,
		/// где Длина_Хэша - это длина хэша используемой хэш функции
		/// 
		/// При длине Модуля 2048 бит (256 байт) и хэш-функции SHA256 (длина хэша 32 байта)
		/// максимальная длина шифруемых данных составляет 256 - (2 + 2 * 32) = 190 байт
		/// </remarks>
		private
		int
		Максимальная_Длина_Шифруемых_Данных
		{
			get
			{
				return
				Системный_RSA.KeySize / 8 - (2 + 2 * 32);
			}
		}




		/// <summary>
		/// Создаёт объект RSA, генерируя новые ключи с указанной в битах длиной
		/// </summary>
		/// 
		/// <param name="Длина_Модуля_В_Битах">Длина Модуля в битах</param>
		public
		RSA(int Длина_Модуля_В_Битах)
		{
			Системный_RSA =
			System.Security.Cryptography.RSA.Create(Длина_Модуля_В_Битах);
		}




		/// <summary>
		/// Создаёт объект RSA из имеющегося набора RSA ключей
		/// </summary>
		/// 
		/// <param name="RSA_Ключи">RSA ключи</param>
		public
		RSA(RSAParameters RSA_Ключи)
		{
			Системный_RSA =
			System.Security.Cryptography.RSA.Create(RSA_Ключи);
		}




		/// <summary>
		/// Экспортировать RSA ключи.
		/// Включая или не включая секретные ключи.
		/// </summary>
		/// 
		/// <param name="Включая_Секретные_Ключи">Включать ли в набор секретные ключи</param>
		public
		RSAParameters
		Экспортировать_Ключи(bool Включая_Секретные_Ключи)
		{
			return
			Системный_RSA.ExportParameters(Включая_Секретные_Ключи);
		}




		/// <summary>
		/// Шифрует данные с помощью открытого ключа.
		/// Возвращает зашифрованные данные.
		/// </summary>
		/// 
		/// <param name="Данные">Данные, которые нужно зашифровать</param>
		public
		byte[]
		Зашифровать(byte[] Данные)
		{
			if (Данные == null)
			{
				throw
				new
				ArgumentNullException("Данные == null");
			}

			if (Данные.Length > Максимальная_Длина_Шифруемых_Данных)
			{
				throw
				new
				CryptographicException($"Длина данных ({Данные.Length}) превышает максимально допустимую ({Максимальная_Длина_Шифруемых_Данных}) при выбранной схеме шифрования");
			}




			return
			Системный_RSA.Encrypt
			(
				data:		Данные,
				padding:	RSAEncryptionPadding.OaepSHA256
			);
		}




		/// <summary>
		/// Дешифрует данные с помощью закрытого ключа.
		/// Возвращает дешифрованные данные.
		/// </summary>
		/// 
		/// <param name="Данные">Данные, которые нужно дешифровать</param>
		public
		byte[]
		Дешифровать(byte[] Данные)
		{
			if (Данные == null)
			{
				throw
				new
				ArgumentNullException("Данные == null");
			}




			return
			Системный_RSA.Decrypt
			(
				data:		Данные,
				padding:	RSAEncryptionPadding.OaepSHA256
			);
		}




		/// <summary>
		/// Возвращает хэш-функцию, которая формирует хэш с указанной длиной
		/// </summary>
		private
		static
		HashAlgorithmName
		Хэш_Функция(int Длина_Хэша_В_Байтах)
		{
			switch(Длина_Хэша_В_Байтах)
			{
				// MD5 - 128 бит - 16 байт
				case 16:
					{
						return
						HashAlgorithmName.MD5;
					}

				// SHA1 - 160 бит - 20 байт
				case 20:
					{
						return
						HashAlgorithmName.SHA1;
					}

				// SHA256 - 256 бит - 32 байта
				case 32:
					{
						return
						HashAlgorithmName.SHA256;
					}

				// SHA384 - 384 бита - 48 байт
				case 48:
					{
						return
						HashAlgorithmName.SHA384;
					}

				// SHA512 - 512 бит - 64 байта
				case 64:
					{
						return
						HashAlgorithmName.SHA512;
					}

				default:
					{
						throw
						new
						Exception($"Неизвестная длина хэша. Длина_Хэша_В_Байтах = {Длина_Хэша_В_Байтах}.");
					}
			}
		}




		/// <summary>
		/// Подписывает хэш с помощью закрытого ключа.
		/// Возвращает подпись.
		/// </summary>
		/// 
		/// <param name="Хэш">Хэш</param>
		public
		byte[]
		Подписать_Хэш(byte[] Хэш)
		{
			if (Хэш == null)
			{
				throw
				new
				ArgumentNullException("Хэш == null");
			}




			var
			Хэш_Функция =
			RSA.Хэш_Функция(Хэш.Length);




			return
			Системный_RSA.SignHash
			(
				hash:				Хэш,
				hashAlgorithm:		Хэш_Функция,
				padding:			RSASignaturePadding.Pss
			);
		}




		/// <summary>
		/// Проверяет подпись хэша с помощью открытого ключа.
		/// Возвращает bool - действительна ли подпись.
		/// </summary>
		/// 
		/// <param name="Хэш">Хэш</param>
		/// <param name="Подпись">Подпись</param>
		public
		bool
		Проверить_Подпись_Хэша
		(
			byte[] Хэш,
			byte[] Подпись
		)
		{
			if (Хэш == null)
			{
				throw
				new
				ArgumentNullException("Хэш == null");
			}

			if (Подпись == null)
			{
				throw
				new
				ArgumentNullException("Подпись == null");
			}




			var
			Хэш_Функция =
			RSA.Хэш_Функция(Хэш.Length);




			return
			Системный_RSA.VerifyHash
			(
				hash:				Хэш,
				signature:			Подпись,
				hashAlgorithm:		Хэш_Функция,
				padding:			RSASignaturePadding.Pss
			);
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

				Системный_RSA.Dispose();
			}

			/* Освобождаем неуправляемые ресурсы */

			Disposed = true;
		}
	}
}
