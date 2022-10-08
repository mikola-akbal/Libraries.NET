#if РАЗРАБОТКА

using System;
using System.Collections.Concurrent;
using System.Threading;

namespace Утилиты
{
	public static partial class Отладка
	{
		/// <summary>
		/// Мьютекс для Сборки
		/// </summary>
		private static Mutex Мьютекс(string Сборка)
		{
			string Имя = $"Global-476ED2E7-7AC5-4292-87BB-2D23B6986B8E-{Сборка}";




			Mutex Мьютекс;

			if (Мьютексы.TryGetValue(Имя, out Мьютекс))
			{
				return Мьютекс;
			}




			Мьютекс = new Mutex(initiallyOwned: false, name: Имя);

			if (Мьютексы.TryAdd(Имя, Мьютекс))
			{
				return Мьютекс;
			}




			if (Мьютексы.TryGetValue(Имя, out Мьютекс))
			{
				return Мьютекс;
			}
			else
			{
				throw new Exception("Сюда управление доходить не должно");
			}
		}




		/// <summary>
		/// Словарь, отображающий Имя Мьютекса на Мьютекс
		/// </summary>
		private static ConcurrentDictionary<string, Mutex> Мьютексы = new ConcurrentDictionary<string, Mutex>();
	}
}

#endif
