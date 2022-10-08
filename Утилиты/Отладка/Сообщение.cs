#if РАЗРАБОТКА

using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;

namespace Утилиты
{
	/// <summary>
	/// Отладка
	/// </summary>
	public static partial class Отладка
	{
		/// <summary>
		/// Записывает Сообщение в Файл Отладки - внутренний метод
		/// </summary>
		/// 
		/// <param name="Метод">Метод, записывающий отладочное сообщение</param>
		/// <param name="Сообщение">Сообщение</param>
		private static void Сообщение(MethodBase Метод, string Сообщение)
		{
			string Запись = Отладка.Запись(Метод, Сообщение);

			// Метод.Module.Assembly.GetName().Name = Client
			string Сборка = Метод.Module.Assembly.GetName().Name;

			string Файл = Отладка.Файл(Сборка);

			var Мьютекс = Отладка.Мьютекс(Сборка);

			Мьютекс.WaitOne();

			try
			{
				using (var Файловый_Поток = new FileStream(Файл,
														   FileMode.Append, FileAccess.Write, FileShare.Read,
														   bufferSize: 4096, useAsync: false))
				{
					// Если файл совсем пустой - вставляем BOM UTF-16 LE
					if (Файловый_Поток.Length == 0)
					{
						byte[] BOM_UTF_16_LE = new byte[2] { 0xFF, 0xFE };

						Файловый_Поток.Write(BOM_UTF_16_LE, 0, BOM_UTF_16_LE.Length);
					}




					byte[] Байты = Encoding.Unicode.GetBytes(Запись);

					Файловый_Поток.Write(Байты, 0, Байты.Length);
				}
			}

			finally
			{
				Мьютекс.ReleaseMutex();
			}
		}




		/// <summary>
		/// Записывает Сообщение в Файл Отладки
		/// </summary>
		/// 
		/// <remarks>
		/// Интерфейсный метод - должен вызывацца пользовательским кодом, использует трассировку стека
		/// </remarks>
		/// 
		/// <param name="Сообщение">Сообщение</param>
		public static void Сообщение(string Сообщение)
		{
			var Трассировка_Стека = new StackTrace();

			var Фрейм = Трассировка_Стека.GetFrame(1); // Вызвавший метод

			var Метод = Фрейм.GetMethod();

			Отладка.Сообщение(Метод, Сообщение);
		}
	}
}

#endif
