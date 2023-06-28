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
		/// Синхронно сохраняет настройку SByte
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
		Сохранить_SByte
		(
			string Относительный_Путь,
			SByte Значение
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
			new byte[1]
			{ (byte)Значение };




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
		/// Асинхронно сохраняет настройку SByte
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
		Сохранить_SByte_Async
		(
			string Относительный_Путь,
			SByte Значение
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
			new byte[1]
			{ (byte)Значение };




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




		/// <summary>
		/// Синхронно сохраняет настройку Byte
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
		Сохранить_Byte
		(
			string Относительный_Путь,
			Byte Значение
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
			new byte[1]
			{ Значение };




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
		/// Асинхронно сохраняет настройку Byte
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
		Сохранить_Byte_Async
		(
			string Относительный_Путь,
			Byte Значение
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
			new byte[1]
			{ Значение };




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




		/// <summary>
		/// Синхронно сохраняет настройку Int16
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
		Сохранить_Int16
		(
			string Относительный_Путь,
			Int16 Значение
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
		/// Асинхронно сохраняет настройку Int16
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
		Сохранить_Int16_Async
		(
			string Относительный_Путь,
			Int16 Значение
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




		/// <summary>
		/// Синхронно сохраняет настройку UInt16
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
		Сохранить_UInt16
		(
			string Относительный_Путь,
			UInt16 Значение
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
		/// Асинхронно сохраняет настройку UInt16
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
		Сохранить_UInt16_Async
		(
			string Относительный_Путь,
			UInt16 Значение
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




		/// <summary>
		/// Синхронно сохраняет настройку Int32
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
		Сохранить_Int32
		(
			string Относительный_Путь,
			Int32 Значение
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
		/// Асинхронно сохраняет настройку Int32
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
		Сохранить_Int32_Async
		(
			string Относительный_Путь,
			Int32 Значение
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




		/// <summary>
		/// Синхронно сохраняет настройку Int64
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
		Сохранить_Int64
		(
			string Относительный_Путь,
			Int64 Значение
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
		/// Асинхронно сохраняет настройку Int64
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
		Сохранить_Int64_Async
		(
			string Относительный_Путь,
			Int64 Значение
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




		/// <summary>
		/// Синхронно сохраняет настройку UInt64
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
		Сохранить_UInt64
		(
			string Относительный_Путь,
			UInt64 Значение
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
		/// Асинхронно сохраняет настройку UInt64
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
		Сохранить_UInt64_Async
		(
			string Относительный_Путь,
			UInt64 Значение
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




		/// <summary>
		/// Синхронно сохраняет настройку Float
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
		Сохранить_Float
		(
			string Относительный_Путь,
			float Значение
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
		/// Асинхронно сохраняет настройку Float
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
		Сохранить_Float_Async
		(
			string Относительный_Путь,
			float Значение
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




		/// <summary>
		/// Синхронно сохраняет настройку Double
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
		Сохранить_Double
		(
			string Относительный_Путь,
			double Значение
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
		/// Асинхронно сохраняет настройку Double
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
		Сохранить_Double_Async
		(
			string Относительный_Путь,
			double Значение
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
