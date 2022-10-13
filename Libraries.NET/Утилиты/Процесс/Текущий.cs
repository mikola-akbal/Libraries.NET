using System.Diagnostics;
using System.IO;

namespace Утилиты
{
	/// <summary>
	/// Процесс
	/// </summary>
	namespace Процесс
	{
		/// <summary>
		/// Текущий Процесс
		/// </summary>
		public static class Текущий
		{
			/// <summary>
			/// Возвращает полный путь к исполнимому файлу Текущего Процесса
			/// </summary>
			public static string Путь_Исполнимого_Файла
			{
				get
				{
					return Process.GetCurrentProcess().MainModule.FileName;
				}
			}




			/// <summary>
			/// Возвращает полный путь к папке исполнимого файла (без слэша на конце)
			/// </summary>
			public static string Папка_Исполнимого_Файла
			{
				get
				{
					return Path.GetDirectoryName(Путь_Исполнимого_Файла);
				}
			}




			/// <summary>
			/// Возвращает имя исполнимого файла Текущего Процесса
			/// </summary>
			/// 
			/// <remarks>
			/// 
			/// </remarks>
			public static string Имя_Исполнимого_Файла
			{
				get
				{
					return Path.GetFileName(Путь_Исполнимого_Файла);
				}
			}




			/// <summary>
			/// Возвращает имя исполнимого файла Текущего Процесса без расширения
			/// </summary>
			/// 
			/// <remarks>
			/// 
			/// </remarks>
			public static string Имя_Исполнимого_Файла_Без_Расширения
			{
				get
				{
					return Path.GetFileNameWithoutExtension(Путь_Исполнимого_Файла);
				}
			}
		}
	}
}
