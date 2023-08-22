using System.Diagnostics;




namespace
Утилиты
{
	/// <summary>
	/// Процесс
	/// </summary>
	namespace Процесс
	{
		/// <summary>
		/// Текущий Процесс
		/// </summary>
		public
		static
		class
		Текущий
		{
			private
			static
			string
			путь_исполнимого_файла =
			null;




			/// <summary>
			/// Возвращает полный путь к исполнимому файлу Текущего Процесса
			/// </summary>
			public
			static
			string
			Путь_Исполнимого_Файла
			{
				get
				{
					if (путь_исполнимого_файла == null)
					{
						путь_исполнимого_файла =
						Process.GetCurrentProcess().MainModule.FileName;
					}




					return
					путь_исполнимого_файла;
				}
			}




			private
			static
			string
			папка_исполнимого_файла =
			null;




			/// <summary>
			/// Возвращает полный путь к папке исполнимого файла (без слэша на конце)
			/// </summary>
			public
			static
			string
			Папка_Исполнимого_Файла
			{
				get
				{
					if (папка_исполнимого_файла == null)
					{
						папка_исполнимого_файла =
						Path.GetDirectoryName(Путь_Исполнимого_Файла);
					}




					return
					папка_исполнимого_файла;
				}
			}




			private
			static
			string
			имя_исполнимого_файла =
			null;




			/// <summary>
			/// Возвращает имя исполнимого файла Текущего Процесса
			/// </summary>
			public
			static
			string
			Имя_Исполнимого_Файла
			{
				get
				{
					if (имя_исполнимого_файла == null)
					{
						имя_исполнимого_файла =
						Path.GetFileName(Путь_Исполнимого_Файла);
					}




					return
					имя_исполнимого_файла;
				}
			}




			private
			static
			string
			имя_исполнимого_файла_без_расширения =
			null;




			/// <summary>
			/// Возвращает имя исполнимого файла Текущего Процесса без расширения
			/// </summary>
			public
			static
			string
			Имя_Исполнимого_Файла_Без_Расширения
			{
				get
				{
					if (имя_исполнимого_файла_без_расширения == null)
					{
						имя_исполнимого_файла_без_расширения =
						Path.GetFileNameWithoutExtension(Путь_Исполнимого_Файла);
					}




					return
					имя_исполнимого_файла_без_расширения;
				}
			}
		}
	}
}
