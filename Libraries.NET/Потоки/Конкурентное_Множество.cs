using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Потоки
{
	/// <summary>
	/// Конкурентное множество с высокопроизводительными потокобезопасными методами на основе хэш-функций
	/// </summary>
	public class Конкурентное_Множество<T>
	{
		/// <summary>
		/// ConcurrentDictionary, на основе которого реализовано Конкурентное_Множество.
		/// Сохраняем T в качестве ключа и 0 в качестве значения.
		/// </summary>
		private readonly ConcurrentDictionary<T, byte> Конкурентный_Словарь;




		/// <summary>
		/// Создаёт конкурентное множество с указанной начальной ёмкостью
		/// </summary>
		/// 
		/// <param name="Начальная_Ёмкость">Начальная ёмкость множества</param>
		public Конкурентное_Множество(int Начальная_Ёмкость)
		{
			// Оценочное число потоков, которые будут обновлять множество конкурентно
			// 
			// The higher the concurrencyLevel, the higher the theoretical number of operations
			// that could be performed concurrently on the ConcurrentDictionary.
			// However, global operations like resizing the dictionary take longer as the concurrencyLevel rises.
			int Уровень_Конкурентности = Environment.ProcessorCount * 2;

			Конкурентный_Словарь = new ConcurrentDictionary<T, byte>(Уровень_Конкурентности, Начальная_Ёмкость);
		}




		/// <summary>
		/// Добавляет элемент в множество.
		/// Возвращает true, если элемент добавлен.
		/// Возвращает false, если элемент уже присутствует в множестве.
		/// </summary>
		/// 
		/// <param name="Элемент">Элемент, добавляемый в множество</param>
		public bool TryAdd(T Элемент)
		{
			return Конкурентный_Словарь.TryAdd(Элемент, 0);
		}




		/// <summary>
		/// Удаляет элемент из множества.
		/// Возвращает true, если элемент был найден и удалён.
		/// Возвращает false, если элемент не был найден.
		/// </summary>
		/// 
		/// <param name="Элемент">Элемент, удаляемый из множества</param>
		public bool TryRemove(T Элемент)
		{
			return Конкурентный_Словарь.TryRemove(Элемент, out _);
		}




		/// <summary>
		/// Возвращает коллекцию, содержащую элементы множества
		/// </summary>
		public ICollection<T> ToCollection()
		{
			return Конкурентный_Словарь.Keys;
		}




		/// <summary>
		/// Возвращает число элементов в множестве
		/// </summary>
		public int Количество
		{
			get
			{
				return Конкурентный_Словарь.Count;
			}
		}




		/// <summary>
		/// Возвращает перечислитель множества - конкурентный и динамический
		/// </summary>
		public IEnumerator<T> GetEnumerator()
		{
			return new Перечислитель_Конкурентного_Множества<T>(Конкурентный_Словарь.GetEnumerator());
		}




		/// <summary>
		/// Перечислитель Конкурентного_Множества
		/// </summary>
		private class Перечислитель_Конкурентного_Множества<U> : IEnumerator<U>
		{
			private readonly IEnumerator<KeyValuePair<U, byte>> Перечислитель_Словаря;

			/// <summary>
			/// Создаёт перечислитель Конкурентного_Множества
			/// </summary>
			/// 
			/// <param name="Перечислитель_Словаря">Перечислитель родительского словаря</param>
			public Перечислитель_Конкурентного_Множества(IEnumerator<KeyValuePair<U, byte>> Перечислитель_Словаря)
			{
				this.Перечислитель_Словаря = Перечислитель_Словаря;
			}

			public bool MoveNext()
			{
				return Перечислитель_Словаря.MoveNext();
			}

			public void Reset()
			{
				Перечислитель_Словаря.Reset();
			}

			public U Current
			{
				get
				{
					return Перечислитель_Словаря.Current.Key;
				}
			}

			object IEnumerator.Current
			{
				get
				{
					return Перечислитель_Словаря.Current.Key;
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

					Перечислитель_Словаря.Dispose();
				}

				/* Освобождаем неуправляемые ресурсы */

				Disposed = true;
			}
		}
	}
}
