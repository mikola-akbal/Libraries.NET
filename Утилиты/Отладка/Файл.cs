#if РАЗРАБОТКА

namespace Утилиты
{
	public static partial class Отладка
	{
		/// <summary>
		/// Папка, в которой сохраняем все Файлы Отладки - без слэша на конце
		/// </summary>
		private const string Папка = "C:\\Users\\acbaile\\Desktop";




		/// <summary>
		/// Файл для Сборки
		/// </summary>
		private static string Файл(string Сборка)
		{
			return $"{Папка}\\{Сборка}.txt";
		}
	}
}

#endif
