using System.Text;




namespace Утилиты
{
	public
	static
	partial
	class
	Настройки
	{
		/// <summary>
		/// Синхронно читает настройку String, и возвращает её значение.
		/// Если Настройка отсутствует, возвращает null.
		/// </summary>
		/// 
		/// <param name="Относительный_Путь">
		/// Относительный путь к файлу Настройки.
		/// Отсчитывается от папки Settings, находящейся рядом с исполнимым файлом.
		/// Например: "Folder\\SubFolder\\File".
		/// </param>
		/// 
		/// <returns>
		/// Значение настройки, может быть равно null
		/// </returns>
		public
		static
		string
		Прочитать_String(string Относительный_Путь)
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




			try
			{
				using
				(
					var
					Файловый_Поток =
					new FileStream
					(
						path:			Полный_Путь,
						mode:			FileMode.Open,
						access:			FileAccess.Read,
						share:			FileShare.Read,
						bufferSize:		4096
					)
				)
				{
					if (Файловый_Поток.Length > Int32.MaxValue)
					{
						throw
						new
						Exception($"Файловый_Поток.Length ({Файловый_Поток.Length}) > Int32.MaxValue ({Int32.MaxValue})");
					}




					byte[]
					Содержимое_Файла =
					new
					byte[Файловый_Поток.Length];




					Файловый_Поток.Прочитать(Содержимое_Файла);




					Int32
					Смещение =
					0;




					string
					Значение =
					Сериализация.String.Прочитать
					(
						Массив_Байтов:		Содержимое_Файла,
						Смещение:			ref Смещение
					);




					if (Смещение != Содержимое_Файла.Length)
					{
						throw
						new
						Exception($"Смещение ({Смещение}) != Содержимое_Файла.Length ({Содержимое_Файла.Length})");
					}




					return
					Значение;
				}
			}
			catch (DirectoryNotFoundException)
			{
				return
				null;
			}
			catch (FileNotFoundException)
			{
				return
				null;
			}
		}




		/// <summary>
		/// Асинхронно читает настройку String, и возвращает её значение.
		/// Если Настройка отсутствует, возвращает null.
		/// </summary>
		/// 
		/// <param name="Относительный_Путь">
		/// Относительный путь к файлу Настройки.
		/// Отсчитывается от папки Settings, находящейся рядом с исполнимым файлом.
		/// Например: "Folder\\SubFolder\\File".
		/// </param>
		/// 
		/// <returns>
		/// Значение настройки, может быть равно null
		/// </returns>
		public
		static
		async
		Task<string>
		Прочитать_String_Async(string Относительный_Путь)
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




			try
			{
				using
				(
					var
					Файловый_Поток =
					new FileStream
					(
						path:			Полный_Путь,
						mode:			FileMode.Open,
						access:			FileAccess.Read,
						share:			FileShare.Read,
						bufferSize:		4096
					)
				)
				{
					if (Файловый_Поток.Length > Int32.MaxValue)
					{
						throw
						new
						Exception($"Файловый_Поток.Length ({Файловый_Поток.Length}) > Int32.MaxValue ({Int32.MaxValue})");
					}




					byte[]
					Содержимое_Файла =
					new
					byte[Файловый_Поток.Length];




					await
					Файловый_Поток.Прочитать_Async(Содержимое_Файла);




					Int32
					Смещение =
					0;




					string
					Значение =
					Сериализация.String.Прочитать
					(
						Массив_Байтов:		Содержимое_Файла,
						Смещение:			ref Смещение
					);




					if (Смещение != Содержимое_Файла.Length)
					{
						throw
						new
						Exception($"Смещение ({Смещение}) != Содержимое_Файла.Length ({Содержимое_Файла.Length})");
					}




					return
					Значение;
				}
			}
			catch (DirectoryNotFoundException)
			{
				return
				null;
			}
			catch (FileNotFoundException)
			{
				return
				null;
			}
		}
	}
}
