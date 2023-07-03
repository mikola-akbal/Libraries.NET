using System;
using System.Diagnostics;
using System.Net.Sockets;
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
		/// Записывает описание Исключения в Файл Отладки
		/// </summary>
		/// 
		/// <remarks>
		/// Интерфейсный метод - должен вызываться пользовательским кодом, использует трассировку стека
		/// </remarks>
		/// 
		/// <param name="Префикс">Префикс перед описанием Исключения</param>
		/// <param name="Исключение">Исключение</param>
		public
		static
		void
		Исключение
		(
			string Префикс,
			Exception Исключение
		)
		{
			var Трассировка_Стека = new StackTrace();

			var Фрейм = Трассировка_Стека.GetFrame(1); // Вызвавший метод

			var Метод = Фрейм.GetMethod();




			var Строитель_Строки = new StringBuilder(4000);

			Строитель_Строки.Append(Префикс);

			Строитель_Строки.Append("\r\n");

			Строитель_Строки.Append($"Тип исключения = {Исключение.GetType().Name}\r\n");

			if (Исключение is SocketException)
			{
				var SocketException = Исключение as SocketException;

				Строитель_Строки.Append($"SocketException.SocketErrorCode = {SocketException.SocketErrorCode}\r\n");
				Строитель_Строки.Append($"SocketException.ErrorCode = {SocketException.ErrorCode}\r\n");
				Строитель_Строки.Append($"SocketException.NativeErrorCode = {SocketException.NativeErrorCode}\r\n");
			}

			Строитель_Строки.Append($"Сообщение = {Исключение.Message}\r\n");
			Строитель_Строки.Append($"Источник = {Исключение.Source}\r\n");
			Строитель_Строки.Append($"Метод, создавший исключение = {Исключение.TargetSite}\r\n");
			Строитель_Строки.Append($"Трассировка стека = {Исключение.StackTrace}\r\n");

			// Если есть внутреннее исключение
			if (Исключение.InnerException != null)
			{
				Строитель_Строки.Append("\r\n");

				Строитель_Строки.Append("Есть внутреннее исключение. Далее следует стек:");

				Строитель_Строки.Append("\r\n");

				var Текущее_Исключение = Исключение.InnerException;

				// Проходим по стеку - исключения могут быть вложенными
				UInt64 Индекс_В_Стеке = 1;
				while (Текущее_Исключение != null)
				{
					Строитель_Строки.Append($"Индекс в стеке = {Индекс_В_Стеке}\r\n");

					Строитель_Строки.Append($"Тип исключения = {Текущее_Исключение.GetType().Name}\r\n");
					Строитель_Строки.Append($"Сообщение = {Текущее_Исключение.Message}\r\n");
					Строитель_Строки.Append($"Источник = {Текущее_Исключение.Source}\r\n");
					Строитель_Строки.Append($"Метод, создавший исключение = {Текущее_Исключение.TargetSite}\r\n");
					Строитель_Строки.Append($"Трассировка стека = {Текущее_Исключение.StackTrace}\r\n");

					Строитель_Строки.Append("\r\n");

					Текущее_Исключение = Текущее_Исключение.InnerException;
					Индекс_В_Стеке++;
				}
			}




			string Сообщение = Строитель_Строки.ToString();

			Журнал.Сообщение(Метод, Сообщение);
		}
	}
}
