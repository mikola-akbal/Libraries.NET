using System;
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
		/// Записывает Исключение в Журнал
		/// </summary>
		/// 
		/// <remarks>
		/// Съедает все исключения, возникающие в этом методе
		/// </remarks>
		public
		static
		void
		Исключение(Exception Исключение)
		{
			try
			{
				if (Исключение == null)
				{
					throw
					new
					ArgumentNullException("Исключение == null");
				}




				var
				Строитель_Строки =
				new StringBuilder(4000);




				Строитель_Строки.Append("------------------------------------------------------\r\n");

				Строитель_Строки.Append("Исключение:\r\n");

				Строитель_Строки.Append($"Имя типа = {Исключение.GetType().Name}\r\n");

				Строитель_Строки.Append($"Сообщение = {Исключение.Message}\r\n");




				if (Исключение is SocketException)
				{
					var
					SocketException =
					Исключение as SocketException;




					Строитель_Строки.Append($"SocketException.SocketErrorCode = {SocketException.SocketErrorCode}\r\n");

					Строитель_Строки.Append($"SocketException.ErrorCode = {SocketException.ErrorCode}\r\n");

					Строитель_Строки.Append($"SocketException.NativeErrorCode = {SocketException.NativeErrorCode}\r\n");
				}




				Строитель_Строки.Append($"Источник = {Исключение.Source}\r\n");

				Строитель_Строки.Append($"Метод, создавший исключение = {Исключение.TargetSite}\r\n");

				Строитель_Строки.Append($"Трассировка стека = {Исключение.StackTrace}\r\n");




				// Если есть внутреннее исключение
				if (Исключение.InnerException != null)
				{
					Строитель_Строки.Append("\r\n");

					Строитель_Строки.Append("Есть внутреннее исключение. Далее следует стек исключений:");

					Строитель_Строки.Append("\r\n");




					var
					Текущее_Исключение =
					Исключение.InnerException;




					// Проходим по стеку - исключения могут быть вложенными

					UInt64 Индекс_В_Стеке = 1;

					while (Текущее_Исключение != null)
					{
						Строитель_Строки.Append($"Индекс исключения в стеке исключений = {Индекс_В_Стеке}\r\n");

						Строитель_Строки.Append($"Имя типа = {Текущее_Исключение.GetType().Name}\r\n");

						Строитель_Строки.Append($"Сообщение = {Текущее_Исключение.Message}\r\n");

						Строитель_Строки.Append($"Источник = {Текущее_Исключение.Source}\r\n");

						Строитель_Строки.Append($"Метод, создавший исключение = {Текущее_Исключение.TargetSite}\r\n");

						Строитель_Строки.Append($"Трассировка стека = {Текущее_Исключение.StackTrace}\r\n");

						Строитель_Строки.Append("\r\n");

						Текущее_Исключение = Текущее_Исключение.InnerException;

						Индекс_В_Стеке++;
					}
				}




				string
				Сообщение =
				Строитель_Строки.ToString();




				Журнал.Сообщение(Сообщение);
			}
			catch (Exception)
			{
				// Съедаем все исключения
			}
		}
	}
}
