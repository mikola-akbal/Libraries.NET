using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;




namespace Утилиты
{
	public
	static
	partial
	class
	Журнал
	{
		/// <summary>
		/// Записывает Сообщение в Файл Отладки - внутренний метод
		/// </summary>
		/// 
		/// <param name="Метод">Метод, записывающий отладочное сообщение</param>
		/// <param name="Сообщение">Сообщение</param>
		private
		static
		void
		Сообщение
		(
			MethodBase Метод,
			string Сообщение
		)
		{
			string Запись = Журнал.Сформировать_Текст_Записи(Метод, Сообщение);

			string Сборка = Метод.Module.Assembly.GetName().FullName;

			string Файл = Журнал.Файл(Сборка);

			var Мьютекс = Журнал.Мьютекс(Сборка);

			Мьютекс.WaitOne();

			try
			{
				using
				(
					var
					Файловый_Поток =
					new FileStream
					(
						path:			Файл,
						mode:			FileMode.Append,
						access:			FileAccess.Write,
						share:			FileShare.Read,
						bufferSize:		4096
					)
				)
				{
					// Если файл совсем пустой - вставляем BOM UTF-16 LE
					if (Файловый_Поток.Length == 0)
					{
						byte[]
						BOM_UTF_16_LE =
						new byte[2] { 0xFF, 0xFE };




						Файловый_Поток.Записать(BOM_UTF_16_LE);
					}




					byte[] Байты = Encoding.Unicode.GetBytes(Запись);

					Файловый_Поток.Записать(Байты);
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
		/// Интерфейсный метод - должен вызываться пользовательским кодом, использует трассировку стека
		/// </remarks>
		/// 
		/// <param name="Сообщение">Сообщение</param>
		public
		static
		void
		Сообщение(string Сообщение)
		{
			var Трассировка_Стека = new StackTrace();

			var Фрейм = Трассировка_Стека.GetFrame(1); // Вызвавший метод

			var Метод = Фрейм.GetMethod();

			Журнал.Сообщение(Метод, Сообщение);
		}
	}
}
