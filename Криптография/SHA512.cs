using System;
using System.Text;
using Потоки;

namespace Криптография
{
	/// <summary>
	/// Хэш SHA2-512.
	/// Длина хэша - 64 байта.
	/// </summary>
	/// 
	/// <remarks>
	/// Использует пул System.Security.Cryptography.SHA512, ускоряющий получение хэшей
	/// </remarks>
	public class SHA512 : IDisposable
	{
		/// <summary>
		/// Длина хэша SHA512 в байтах
		/// </summary>
		public const int Длина_Хэша = 64;




		/// <summary>
		/// Пул вычислителей SHA512
		/// </summary>
		private readonly Конкурентный_Пул<System.Security.Cryptography.SHA512> Пул = new Конкурентный_Пул<System.Security.Cryptography.SHA512>();




		/// <summary>
		/// Выдаёт вычислитель SHA512 - берёт из пула или создаёт новый
		/// </summary>
		private System.Security.Cryptography.SHA512 Выдать_SHA512()
		{
			/* Берём SHA512 из пула, если пул пустой - создаём */

			System.Security.Cryptography.SHA512 SHA512;

			if (!Пул.Выдать(out SHA512))
			{
				SHA512 = System.Security.Cryptography.SHA512.Create();
			}

			return SHA512;
		}




		/// <summary>
		/// Вычисляет и возвращает 64-байтовый хэш SHA512
		/// </summary>
		/// 
		/// <param name="Буфер">Буфер, хэш которого нужно вычислить</param>
		public byte[] Хэш(byte[] Буфер)
		{
			var SHA512 = Выдать_SHA512();

			byte[] Хэш = SHA512.ComputeHash(Буфер);

			Пул.Вернуть(SHA512);

			return Хэш;
		}




		/// <summary>
		/// Вычисляет и возвращает 64-байтовый хэш SHA512
		/// </summary>
		/// 
		/// <param name="Буфер">Буфер, содержащий область, хэш которой нужно вычислить</param>
		/// <param name="Смещение">Смещение в Буфере, с которого начинаецца область</param>
		/// <param name="Длина">Длина области в байтах</param>
		public byte[] Хэш(byte[] Буфер, int Смещение, int Длина)
		{
			var SHA512 = Выдать_SHA512();

			byte[] Хэш = SHA512.ComputeHash(Буфер, Смещение, Длина);

			Пул.Вернуть(SHA512);

			return Хэш;
		}




		/// <summary>
		/// Вычисляет и возвращает 64-байтовый хэш SHA512 Строки
		/// </summary>
		/// 
		/// <param name="Строка">Строка, хэш которой нужно вычислить</param>
		/// 
		/// <remarks>
		/// Строка преобразуецца в массив байтов в кодировке Unicode (UTF-16 LE),
		/// и вычисляецца хэш SHA512 этого массива
		/// </remarks>
		public byte[] Хэш(string Строка)
		{
			// Кодировку не изменяй, потому что поменяюцца хэши
			// Если поменяешь - станет невозможно использовать уже сохранённые
			// 
			// Преобразование в Unicode должно происходить быстрее, чем в UTF8,
			// потому что C# именно в этом формате строки и хранит
			byte[] Байты = Encoding.Unicode.GetBytes(Строка);

			var SHA512 = Выдать_SHA512();

			byte[] Хэш = SHA512.ComputeHash(Байты);

			Пул.Вернуть(SHA512);

			return Хэш;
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

				System.Security.Cryptography.SHA512 SHA512;

				while (Пул.Выдать(out SHA512))
				{
					SHA512.Dispose();
				}
			}

			/* Освобождаем неуправляемые ресурсы */

			Disposed = true;
		}
	}
}
