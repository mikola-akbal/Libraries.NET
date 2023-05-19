using System;
using System.Security.Cryptography;
using Потоки;

namespace Криптография
{
	/// <summary>
	/// Генератор криптографически сильных случайных чисел
	/// </summary>
	/// 
	/// <remarks>
	/// Использует пул RandomNumberGenerator, ускоряющий получение случайных чисел
	/// </remarks>
	public class Генератор_Криптографически_Сильных_Случайных_Чисел : IDisposable
	{
		/// <summary>
		/// Пул RandomNumberGenerator
		/// </summary>
		private
		readonly
		Конкурентный_Пул<RandomNumberGenerator> Пул =
		new Конкурентный_Пул<RandomNumberGenerator>();




		/// <summary>
		/// Выдаёт RandomNumberGenerator - берёт из пула или создаёт новый
		/// </summary>
		private RandomNumberGenerator Выдать_Генератор()
		{
			/* Берём Генератор из Пула, если Пул пустой - создаём */

			RandomNumberGenerator Генератор;

			if (!Пул.Выдать(out Генератор))
			{
				Генератор = RandomNumberGenerator.Create();
			}

			return Генератор;
		}




		/// <summary>
		/// Заполняет область Буфера криптографически сильными случайными числами
		/// </summary>
		/// 
		/// <param name="Буфер">Буфер, в котором нужно заполнить область</param>
		/// <param name="Смещение">Смещение в Буфере, с которого начинается область</param>
		/// <param name="Длина">Длина области в байтах</param>
		public void Получить_Байты(byte[] Буфер, int Смещение, int Длина)
		{
			var Генератор = Выдать_Генератор();

			Генератор.GetBytes(Буфер, Смещение, Длина);

			Пул.Вернуть(Генератор);
		}




		/// <summary>
		/// Заполняет Буфер криптографически сильными случайными числами
		/// </summary>
		/// 
		/// <param name="Буфер">Буфер, который нужно заполнить</param>
		public void Получить_Байты(byte[] Буфер)
		{
			var Генератор = Выдать_Генератор();

			Генератор.GetBytes(Буфер);

			Пул.Вернуть(Генератор);
		}




		/// <summary>
		/// Заполняет Буферы криптографически сильными случайными числами
		/// </summary>
		/// 
		/// <param name="Буферы">Буферы, которые нужно заполнить</param>
		public void Получить_Байты(params byte[][] Буферы)
		{
			var Генератор = Выдать_Генератор();

			foreach (byte[] Буфер in Буферы)
			{
				Генератор.GetBytes(Буфер);
			}

			Пул.Вернуть(Генератор);
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение double в диапазоне 0...1
		/// </summary>
		public double Получить_Double()
		{
			byte[] Буфер = new byte[sizeof(UInt64)];

			var Генератор = Выдать_Генератор();

			Генератор.GetBytes(Буфер);

			Пул.Вернуть(Генератор);




			UInt64 Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(UInt64 *)Указатель_На_Буфер;
				}
			}

			const double Основание = 0xFFFFFFFFFFFFFFFF;

			return Число / Основание;
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение float в диапазоне 0...1
		/// </summary>
		public float Получить_Float()
		{
			byte[] Буфер = new byte[sizeof(UInt32)];

			var Генератор = Выдать_Генератор();

			Генератор.GetBytes(Буфер);

			Пул.Вернуть(Генератор);




			UInt32 Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(UInt32 *)Указатель_На_Буфер;
				}
			}

			const float Основание = 0xFFFFFFFF;

			return Число / Основание;
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение UInt64
		/// </summary>
		public UInt64 Получить_UInt64()
		{
			byte[] Буфер = new byte[sizeof(UInt64)];

			var Генератор = Выдать_Генератор();

			Генератор.GetBytes(Буфер);

			Пул.Вернуть(Генератор);




			UInt64 Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(UInt64 *)Указатель_На_Буфер;
				}
			}

			return Число;
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение Int64
		/// </summary>
		public Int64 Получить_Int64()
		{
			byte[] Буфер = new byte[sizeof(Int64)];

			var Генератор = Выдать_Генератор();

			Генератор.GetBytes(Буфер);

			Пул.Вернуть(Генератор);




			Int64 Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(Int64 *)Указатель_На_Буфер;
				}
			}

			return Число;
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение UInt32
		/// </summary>
		public UInt32 Получить_UInt32()
		{
			byte[] Буфер = new byte[sizeof(UInt32)];

			var Генератор = Выдать_Генератор();

			Генератор.GetBytes(Буфер);

			Пул.Вернуть(Генератор);




			UInt32 Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(UInt32 *)Указатель_На_Буфер;
				}
			}

			return Число;
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение Int32
		/// </summary>
		public Int32 Получить_Int32()
		{
			byte[] Буфер = new byte[sizeof(Int32)];

			var Генератор = Выдать_Генератор();

			Генератор.GetBytes(Буфер);

			Пул.Вернуть(Генератор);




			Int32 Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(Int32 *)Указатель_На_Буфер;
				}
			}

			return Число;
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение UInt16
		/// </summary>
		public UInt16 Получить_UInt16()
		{
			byte[] Буфер = new byte[sizeof(UInt16)];

			var Генератор = Выдать_Генератор();

			Генератор.GetBytes(Буфер);

			Пул.Вернуть(Генератор);




			UInt16 Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(UInt16 *)Указатель_На_Буфер;
				}
			}

			return Число;
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение Int16
		/// </summary>
		public Int16 Получить_Int16()
		{
			byte[] Буфер = new byte[sizeof(Int16)];

			var Генератор = Выдать_Генератор();

			Генератор.GetBytes(Буфер);

			Пул.Вернуть(Генератор);




			Int16 Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(Int16 *)Указатель_На_Буфер;
				}
			}

			return Число;
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение Byte
		/// </summary>
		public Byte Получить_Byte()
		{
			byte[] Буфер = new byte[sizeof(Byte)];

			var Генератор = Выдать_Генератор();

			Генератор.GetBytes(Буфер);

			Пул.Вернуть(Генератор);

			return Буфер[0];
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение SByte
		/// </summary>
		public SByte Получить_SByte()
		{
			byte[] Буфер = new byte[sizeof(SByte)];

			var Генератор = Выдать_Генератор();

			Генератор.GetBytes(Буфер);

			Пул.Вернуть(Генератор);

			return (SByte)Буфер[0];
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

				RandomNumberGenerator RandomNumberGenerator;

				while (Пул.Выдать(out RandomNumberGenerator))
				{
					RandomNumberGenerator.Dispose();
				}
			}

			/* Освобождаем неуправляемые ресурсы */

			Disposed = true;
		}
	}
}
