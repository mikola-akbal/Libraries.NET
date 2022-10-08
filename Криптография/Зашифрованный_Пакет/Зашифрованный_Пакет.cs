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
		private static readonly Генератор_Криптографически_Сильных_Случайных_Чисел Генератор_Криптографически_Сильных_Случайных_Чисел = new Генератор_Криптографически_Сильных_Случайных_Чисел();




		/// <summary>
		/// Вычислитель хэшей SHA256
		/// </summary>
		private static readonly SHA256 SHA256 = new SHA256();




		/// <summary>
		/// Вычислитель хэшей SHA512
		/// </summary>
		private static readonly SHA512 SHA512 = new SHA512();




		/// <summary>
		/// Шифратор AES256 Random Delta
		/// </summary>
		private readonly AES256_Random_Delta.Шифратор Шифратор;

		/// <summary>
		/// Дешифратор AES256 Random Delta
		/// </summary>
		private readonly AES256_Random_Delta.Дешифратор Дешифратор;




		/// <summary>
		/// Используемый Хэш - SHA256 или SHA512
		/// </summary>
		private readonly Хэш Хэш_;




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

			// Берём из пула AES256_Random_Delta
			var AES256_Random_Delta = Выдать_AES256_Random_Delta();

			// Устанавливаем ключ шифрования - это нужно делать ДО создания шифратора и дешифратора
			AES256_Random_Delta.Ключ = Ключ;

			// Создаём шифратор AES256_Random_Delta
			Шифратор = AES256_Random_Delta.Создать_Шифратор();

			// Создаём дешифратор AES256_Random_Delta
			Дешифратор = AES256_Random_Delta.Создать_Дешифратор();

			// Сбрасываем ключ шифрования
			AES256_Random_Delta.Ключ = null;

			// Возвращаем AES256_Random_Delta обратно в пул
			Пул_AES256_Random_Delta.Вернуть(AES256_Random_Delta);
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

			byte[] Ключ = Криптография.AES256_Random_Delta.Создать_Ключ(Пароль);

			// Берём из пула AES256_Random_Delta
			var AES256_Random_Delta = Выдать_AES256_Random_Delta();

			// Устанавливаем ключ шифрования - это нужно делать ДО создания шифратора и дешифратора
			AES256_Random_Delta.Ключ = Ключ;

			// Создаём шифратор AES256_Random_Delta
			Шифратор = AES256_Random_Delta.Создать_Шифратор();

			// Создаём дешифратор AES256_Random_Delta
			Дешифратор = AES256_Random_Delta.Создать_Дешифратор();

			// Сбрасываем ключ шифрования
			AES256_Random_Delta.Ключ = null;

			// Возвращаем AES256_Random_Delta обратно в пул
			Пул_AES256_Random_Delta.Вернуть(AES256_Random_Delta);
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

				Шифратор.Dispose();
				Дешифратор.Dispose();
			}

			/* Освобождаем неуправляемые ресурсы */

			Disposed = true;
		}
	}
}
