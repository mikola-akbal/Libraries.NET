using System.Diagnostics;

namespace Утилиты
{
	/// <summary>
	/// Трассировка
	/// </summary>
	public static partial class Трассировка
	{
		/// <summary>
		/// Трассирует Ошибку, указывая вызвавший метод
		/// </summary>
		public static void Ошибка(string Сообщение)
		{
			var Трассировка_Стека = new StackTrace();

			var Фрейм = Трассировка_Стека.GetFrame(1); // Вызвавший метод

			var Метод = Фрейм.GetMethod();




			Trace.TraceError($"{Префикс(Метод)} - Ошибка: {Сообщение}");
		}




		/// <summary>
		/// Трассирует Предупреждение, указывая вызвавший метод
		/// </summary>
		public static void Предупреждение(string Сообщение)
		{
			var Трассировка_Стека = new StackTrace();

			var Фрейм = Трассировка_Стека.GetFrame(1); // Вызвавший метод

			var Метод = Фрейм.GetMethod();




			Trace.TraceWarning($"{Префикс(Метод)} - Предупреждение: {Сообщение}");
		}




		/// <summary>
		/// Трассирует Информацию, указывая вызвавший метод
		/// </summary>
		public static void Информация(string Сообщение)
		{
			var Трассировка_Стека = new StackTrace();

			var Фрейм = Трассировка_Стека.GetFrame(1); // Вызвавший метод

			var Метод = Фрейм.GetMethod();




			Trace.TraceInformation($"{Префикс(Метод)} - Информация: {Сообщение}");
		}
	}
}
