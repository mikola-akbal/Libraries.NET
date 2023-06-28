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
		/// Синхронно сохраняет настройку UInt32
		/// </summary>
		/// 
		/// <param name="Относительный_Путь">
		/// Относительный путь к файлу Настройки.
		/// Отсчитывается от папки Settings, находящейся рядом с исполнимым файлом.
		/// Например: "Folder\\SubFolder\\File".
		/// </param>
		/// 
		/// <param name="Значение">Значение Настройки</param>
		public
		static
		void
		Сохранить_UInt32
		(
			string Относительный_Путь,
			UInt32 Значение
		)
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
			Байты_Значения =
			BitConverter.GetBytes(Значение);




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
				Файловый_Поток.Записать(Байты_Значения);
			}
		}




		/// <summary>
		/// Асинхронно сохраняет настройку UInt32
		/// </summary>
		/// 
		/// <param name="Относительный_Путь">
		/// Относительный путь к файлу Настройки.
		/// Отсчитывается от папки Settings, находящейся рядом с исполнимым файлом.
		/// Например: "Folder\\SubFolder\\File".
		/// </param>
		/// 
		/// <param name="Значение">Значение Настройки</param>
		public
		static
		async
		Task
		Сохранить_UInt32_Async
		(
			string Относительный_Путь,
			UInt32 Значение
		)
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
			Байты_Значения =
			BitConverter.GetBytes(Значение);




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
				Файловый_Поток.Записать_Async(Байты_Значения);
			}
		}
	}
}
