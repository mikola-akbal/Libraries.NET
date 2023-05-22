using System;
using System.Threading;
using System.Threading.Tasks;




namespace Потоки
{
	/// <summary>
	/// Семафор
	/// </summary>
	/// 
	/// <remarks>
	/// Семафор с одним "путём".
	/// Имеет асинхронные методы занятия.
	/// Аналогичен Мьютексу, за исключением того, что не идентифицирует потоки, которые его занимают и освобождают.
	/// </remarks>
	public
	class
	Семафор : IDisposable
	{
		/// <summary>
		/// Семафор, с помощью которого реализован Семафор
		/// </summary>
		private
		readonly
		SemaphoreSlim
		SemaphoreSlim;




		/// <summary>
		/// Создаёт Семафор
		/// </summary>
		public
		Семафор()
		{
			// Начальное число свободных "путей" Семафора
			const
			int
			Начальное_Число = 1;




			// Максимальное число "путей" Семафора
			const
			int
			Максимальное_Число = 1;




			SemaphoreSlim =
			new SemaphoreSlim
			(
				initialCount: Начальное_Число,
				maxCount: Максимальное_Число
			);
		}




		/// <summary>
		/// Занимает Семафор асинхронно
		/// </summary>
		public
		async
		Task
		Занять_Async()
		{
			await SemaphoreSlim.WaitAsync();
		}




		/// <summary>
		/// Пытается занять Семафор асинхронно в течение указанного Таймаута.
		/// Возвращает true, если занять удалось.
		/// Возвращает false, если занять не удалось по причине Таймаута.
		/// </summary>
		/// 
		/// <param name="Таймаут">Таймаут в миллисекундах или Timeout.Infinite</param>
		public
		async
		Task<bool>
		Занять_Async(int Таймаут)
		{
			return await SemaphoreSlim.WaitAsync(Таймаут);
		}




		/// <summary>
		/// Занимает Семафор синхронно
		/// </summary>
		public
		void
		Занять()
		{
			SemaphoreSlim.Wait();
		}




		/// <summary>
		/// Освобождает Семафор
		/// </summary>
		public
		void
		Освободить()
		{
			SemaphoreSlim.Release();
		}




		/// <summary>
		/// Свободен ли Семафор в данный момент
		/// </summary>
		public
		bool
		Свободен
		{
			get
			{
				// Если текущее число потоков, которым разрешено войти в Семафор, равно 1 - Семафор свободен
				// Для свободного Семафора равно 1, как только один поток входит - занимает Семафор - уменьшается до 0
				if (SemaphoreSlim.CurrentCount == 1)
				{
					return true;
				}
				// Иначе - Семафор занят
				else
				{
					return false;
				}
			}
		}




		/// <summary>
		/// Занят ли Семафор в данный момент
		/// </summary>
		public
		bool
		Занят
		{
			get
			{
				// Если текущее число потоков, которым разрешено войти в Семафор, равно 0 - Семафор занят
				// Для свободного Семафора равно 1, как только один поток входит - занимает Семафор - уменьшается до 0
				if (SemaphoreSlim.CurrentCount == 0)
				{
					return true;
				}
				// Иначе - Семафор свободен
				else
				{
					return false;
				}
			}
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

				SemaphoreSlim.Dispose();
			}

			/* Освобождаем неуправляемые ресурсы */

			Disposed = true;
		}
	}
}
