using System;
using System.IO;
using System.Threading.Tasks;




namespace Утилиты
{
	public
	static
	partial
	class
	Настройки
	{
		/// <summary>
		/// Синхронно читает настройку Int16, и возвращает её значение.
		/// Если Настройка отсутствует, возвращает null.
		/// </summary>
		/// 
		/// <param name="Относительный_Путь">
		/// Относительный путь к файлу Настройки.
		/// Отсчитывается от папки Settings, находящейся рядом с исполнимым файлом.
		/// Например: "Folder\\SubFolder\\File".
		/// </param>
		public
		static
		Int16?
		Прочитать_Int16(string Относительный_Путь)
		{
			if (string.IsNullOrWhiteSpace(Относительный_Путь))
			{
				throw
				new
				Exception($"Относительный_Путь равен null, или равен пустой строке, или равен строке, состоящей только из пробельных символов");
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
					if (Файловый_Поток.Length != sizeof(Int16))
					{
						throw
						new
						Exception($"Файловый_Поток.Length ({Файловый_Поток.Length}) != sizeof(Int16)");
					}




					byte[]
					Байты_Значения =
					new byte[sizeof(Int16)];




					Файловый_Поток.Прочитать(Байты_Значения);




					return
					BitConverter.ToInt16
					(
						value:			Байты_Значения,
						startIndex:		0
					);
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
		/// Асинхронно читает настройку Int16, и возвращает её значение.
		/// Если Настройка отсутствует, возвращает null.
		/// </summary>
		/// 
		/// <param name="Относительный_Путь">
		/// Относительный путь к файлу Настройки.
		/// Отсчитывается от папки Settings, находящейся рядом с исполнимым файлом.
		/// Например: "Folder\\SubFolder\\File".
		/// </param>
		public
		static
		async
		Task<Int16?>
		Прочитать_Int16_Async(string Относительный_Путь)
		{
			if (string.IsNullOrWhiteSpace(Относительный_Путь))
			{
				throw
				new
				Exception($"Относительный_Путь равен null, или равен пустой строке, или равен строке, состоящей только из пробельных символов");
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
					if (Файловый_Поток.Length != sizeof(Int16))
					{
						throw
						new
						Exception($"Файловый_Поток.Length ({Файловый_Поток.Length}) != sizeof(Int16)");
					}




					byte[]
					Байты_Значения =
					new byte[sizeof(Int16)];




					await
					Файловый_Поток.Прочитать_Async(Байты_Значения);




					return
					BitConverter.ToInt16
					(
						value:			Байты_Значения,
						startIndex:		0
					);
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
