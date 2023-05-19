using System;

namespace Криптография
{
	/// <summary>
	/// Зашифрованный Пакет
	/// </summary>
	public partial class Зашифрованный_Пакет : IDisposable
	{
		/// <summary>
		/// Генератор криптографически сильных случайных чисел
		/// </summary>
		private
		static
		readonly
		Генератор_Криптографически_Сильных_Случайных_Чисел
		Генератор_Криптографически_Сильных_Случайных_Чисел =
		new Генератор_Криптографически_Сильных_Случайных_Чисел();




		/// <summary>
		/// Вычислитель хэшей SHA256
		/// </summary>
		private static readonly SHA256 SHA256 = new SHA256();




		/// <summary>
		/// Вычислитель хэшей SHA512
		/// </summary>
		private static readonly SHA512 SHA512 = new SHA512();




		/// <summary>
		/// AES256 Random Delta
		/// </summary>
		private
		readonly
		AES256_Random_Delta
		AES256_Random_Delta;




		/// <summary>
		/// Используемый Хэш - SHA256 или SHA512
		/// </summary>
		private
		readonly
		Хэш
		Хэш_;




		/// <summary>
		/// Создаёт Зашифрованный Пакет, используя 32-байтный ключ AES
		/// </summary>
		/// 
		/// <param name="Хэш">Используемый Хэш - SHA256 или SHA512</param>
		/// <param name="Ключ">Ключ шифрования/дешифрования AES, 32 байта</param>
		public Зашифрованный_Пакет(Хэш Хэш, byte[] Ключ)
		{
			if (Хэш != Хэш.SHA256 &&
				Хэш != Хэш.SHA512)
			{
				throw new ArgumentException("Неизвестный Хэш");
			}

			if (Ключ == null)
			{
				throw new ArgumentNullException("Ключ не может быть равен null");
			}




			Хэш_ = Хэш;

			AES256_Random_Delta = new AES256_Random_Delta();

			AES256_Random_Delta.Ключ = Ключ;
		}




		/// <summary>
		/// Создаёт Зашифрованный Пакет, используя Пароль
		/// </summary>
		/// 
		/// <param name="Пароль">Пароль шифрования/дешифрования, произвольная строка</param>
		public Зашифрованный_Пакет(Хэш Хэш, string Пароль)
		{
			if (Хэш != Хэш.SHA256 &&
				Хэш != Хэш.SHA512)
			{
				throw new ArgumentException("Неизвестный Хэш");
			}




			Хэш_ = Хэш;

			byte[] Ключ = Создать_Ключ(Пароль);

			AES256_Random_Delta = new AES256_Random_Delta();

			AES256_Random_Delta.Ключ = Ключ;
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
		public static byte[] Создать_Ключ(string Пароль)
		{
			if (Пароль == null)
			{
				throw new ArgumentNullException("Пароль не может быть равен null");
			}




			/* Генерируем из Пароля Ключ шифрования */

			// Берём 64-байтный хэш SHA512
			byte[] Хэш_SHA512 = SHA512.Вычислить_Хэш(Пароль);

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

			byte[] Ключ = new byte[Криптография.AES256_Random_Delta.Длина_Ключа];

			Array.Copy(Хэш_SHA512, 0, Ключ, 0, Криптография.AES256_Random_Delta.Длина_Ключа);

			return Ключ;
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

				AES256_Random_Delta.Dispose();
			}

			/* Освобождаем неуправляемые ресурсы */

			Disposed = true;
		}
	}
}
