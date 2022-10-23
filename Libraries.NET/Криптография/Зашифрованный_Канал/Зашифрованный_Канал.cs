using System;
using Сеть;

namespace Криптография
{
	/// <summary>
	/// Зашифрованный Канал
	/// </summary>
	public partial class Зашифрованный_Канал : IDisposable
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
		/// Канал Сообщений, через который отправляются зашифрованные Сообщения
		/// </summary>
		private readonly Канал_Сообщений Канал_Сообщений;

		/// <summary>
		/// Шифратор AES256 Random Delta
		/// </summary>
		private readonly AES256_Random_Delta.Шифратор Шифратор;

		/// <summary>
		/// Дешифратор AES256 Random Delta
		/// </summary>
		private readonly AES256_Random_Delta.Дешифратор Дешифратор;




		/// <summary>
		/// Создаёт Зашифрованный Канал
		/// </summary>
		/// 
		/// <param name="Канал_Сообщений">Канал Сообщений, через который будут передаваться зашифрованные Сообщения</param>
		/// <param name="Ключ">32-байтный ключ шифрования/дешифрования для AES256_Random_Delta</param>
		public Зашифрованный_Канал(Канал_Сообщений Канал_Сообщений, byte[] Ключ)
		{
			// Устанавливаем канал сообщений
			this.Канал_Сообщений = Канал_Сообщений;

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
		/// Возвращает Сокет Зашифрованного Канала
		/// </summary>
		public Сокет Сокет
		{
			get
			{
				return Канал_Сообщений.Сокет;
			}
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
