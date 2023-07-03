using System;
using System.Reflection;
using System.Text;
using System.Threading;



namespace Утилиты
{
	public
	static
	partial
	class
	Журнал
	{
		/// <summary>
		/// Разделитель
		/// </summary>
		private
		const
		string
		Разделитель =
		"------------------------------------------------------";




		/// <summary>
		/// Формирует Запись
		/// </summary>
		/// 
		/// <param name="Метод">Метод, записывающий отладочное сообщение</param>
		/// <param name="Сообщение">Сообщение</param>
		private
		static
		string
		Сформировать_Текст_Записи
		(
			MethodBase Метод,
			string Сообщение
		)
		{
			if (Сообщение == null)
			{
				Сообщение = "null";
			}




			var
			Строитель_Строки =
			new StringBuilder(500 + Сообщение.Length + Разделитель.Length);




			var
			Сейчас =
			DateTime.Now;

			Строитель_Строки.Append($"{Сейчас.ToString("yyyy.MM.dd HH:mm:ss.fffffff")} - ");




			Строитель_Строки.Append($"ManagedThreadId {Thread.CurrentThread.ManagedThreadId} - ");




			// Метод.DeclaringType.FullName = Клиент.Программа
			// Метод.Name = Main
			// 
			// Геолокация.Кэш+Обновление_+<Задача_Async>d__2.MoveNext

			string
			Имя_Метода =
			$"{Метод.DeclaringType.FullName}.{Метод.Name}";

			Имя_Метода = Имя_Метода.Replace('+', '.');

			Строитель_Строки.Append($"{Имя_Метода} - ");




			Строитель_Строки.Append(Сообщение);




			Строитель_Строки.Append("\r\n");

			Строитель_Строки.Append(Разделитель);

			Строитель_Строки.Append("\r\n");




			string
			Текст_Записи =
			Строитель_Строки.ToString();




			return
			Текст_Записи;
		}
	}
}
