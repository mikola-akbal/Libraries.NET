using System.Text;




namespace
Утилиты
{
	public
	static
	partial
	class
	Настройки
	{
		/// <summary>
		/// Синхронно сохраняет настройку String
		/// </summary>
		/// 
		/// <param name="Относительный_Путь">
		/// Относительный путь к файлу Настройки.
		/// Отсчитывается от папки Settings, находящейся рядом с исполнимым файлом.
		/// Например: "Folder\\SubFolder\\File".
		/// </param>
		/// 
		/// <param name="Значение">Значение Настройки, может быть равно null</param>
		public
		static
		void
		Сохранить_String
		(
			string Относительный_Путь,
			string Значение
		)
		{
			if (string.IsNullOrWhiteSpace(Относительный_Путь))
			{
				throw
				new
				Exception("Относительный_Путь равен null, или равен пустой строке, или равен строке, состоящей только из пробельных символов");
			}




			/// <summary>
			/// Полный путь к файлу Настройки
			/// </summary>
			string
			Полный_Путь =
			$"{Папка}\\{Относительный_Путь}";




			/// <summary>
			/// Полный путь к папке, в которой находится файл Настройки
			/// </summary>
			string
			Папка_Содержащая_Файл_Настройки =
			Path.GetDirectoryName(Полный_Путь);




			if (Directory.Exists(Папка_Содержащая_Файл_Настройки) == false)
			{
				Directory.CreateDirectory(Папка_Содержащая_Файл_Настройки);
			}




			byte[]
			Массив =
			Сериализация.String.В_Дерево_Байтов(Значение).В_Массив();




			using
			(
				var
				Файловый_Поток =
				new FileStream
				(
					path:			Полный_Путь,
					mode:			FileMode.Create,
					access:			FileAccess.Write,
					share:			FileShare.Read,
					bufferSize:		4096
				)
			)
			{
				Файловый_Поток.Записать(Массив);
			}
		}




		/// <summary>
		/// Асинхронно сохраняет настройку String
		/// </summary>
		/// 
		/// <param name="Относительный_Путь">
		/// Относительный путь к файлу Настройки.
		/// Отсчитывается от папки Settings, находящейся рядом с исполнимым файлом.
		/// Например: "Folder\\SubFolder\\File".
		/// </param>
		/// 
		/// <param name="Значение">Значение Настройки, может быть равно null</param>
		public
		static
		async
		Task
		Сохранить_String_Async
		(
			string Относительный_Путь,
			string Значение
		)
		{
			if (string.IsNullOrWhiteSpace(Относительный_Путь))
			{
				throw
				new
				Exception("Относительный_Путь равен null, или равен пустой строке, или равен строке, состоящей только из пробельных символов");
			}




			/// <summary>
			/// Полный путь к файлу Настройки
			/// </summary>
			string
			Полный_Путь =
			$"{Папка}\\{Относительный_Путь}";




			/// <summary>
			/// Полный путь к папке, в которой находится файл Настройки
			/// </summary>
			string
			Папка_Содержащая_Файл_Настройки =
			Path.GetDirectoryName(Полный_Путь);




			if (Directory.Exists(Папка_Содержащая_Файл_Настройки) == false)
			{
				Directory.CreateDirectory(Папка_Содержащая_Файл_Настройки);
			}




			byte[]
			Массив =
			Сериализация.String.В_Дерево_Байтов(Значение).В_Массив();




			using
			(
				var
				Файловый_Поток =
				new FileStream
				(
					path:			Полный_Путь,
					mode:			FileMode.Create,
					access:			FileAccess.Write,
					share:			FileShare.Read,
					bufferSize:		4096
				)
			)
			{
				await
				Файловый_Поток.Записать_Async(Массив);
			}
		}
	}
}
