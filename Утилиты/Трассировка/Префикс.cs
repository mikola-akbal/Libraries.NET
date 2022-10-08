using System;
using System.Reflection;
using System.Text;

namespace Утилиты
{
	public static partial class Трассировка
	{
		/// <summary>
		/// Формирует Префикс
		/// </summary>
		/// 
		/// <param name="Метод">Метод, трассирующий сообщение</param>
		private static string Префикс(MethodBase Метод)
		{
			var Строитель_Строки = new StringBuilder(500);




			var Сейчас = DateTime.Now;

			Строитель_Строки.Append($"{Сейчас.ToString("yyyy.MM.dd HH:mm:ss.fffffff")} - ");




			// Метод.DeclaringType.FullName = Клиент.Программа
			// Метод.Name = Main
			// 
			// Геолокация.Кэш+Обновление_+<Задача_Async>d__2.MoveNext

			string Имя_Метода = $"{Метод.DeclaringType.FullName}.{Метод.Name}";

			Имя_Метода = Имя_Метода.Replace('+', '.');

			Строитель_Строки.Append(Имя_Метода);




			string Префикс = Строитель_Строки.ToString();

			return Префикс;
		}
	}
}
