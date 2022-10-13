namespace Утилиты
{
	public static partial class Отладка
	{
		/// <summary>
		/// Папка, в которой сохраняем все Файлы Отладки - без слэша на конце
		/// </summary>
		private static string Папка
		{
			get
			{
				return Процесс.Текущий.Папка_Исполнимого_Файла;
			}
		}




		/// <summary>
		/// Файл для Сборки
		/// </summary>
		private static string Файл(string Сборка)
		{
			return $"{Папка}\\{Сборка}.Отладка.txt";
		}
	}
}
