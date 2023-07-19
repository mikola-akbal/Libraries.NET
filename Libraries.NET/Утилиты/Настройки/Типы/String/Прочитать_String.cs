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

					if (Файловый_Поток.Length < sizeof(byte))
					{
						throw
						new
						Exception($"Файловый_Поток.Length ({Файловый_Поток.Length}) < sizeof(byte) ({sizeof(byte)})");
					}




					byte[]
					Содержимое_Файла =
					new byte[Файловый_Поток.Length];




					Файловый_Поток.Прочитать(Содержимое_Файла);




					Int32
					Смещение = 0;




					byte
					Строка_Не_Равна_Null =
					Содержимое_Файла[Смещение];

					Смещение += sizeof(byte);




					if (Строка_Не_Равна_Null == 1)
					{
						if (Содержимое_Файла.Length < sizeof(byte) + sizeof(Int32))
						{
							throw
							new
							Exception($"Файловый_Поток.Length ({Файловый_Поток.Length}) < sizeof(byte) + sizeof(Int32) ({sizeof(byte) + sizeof(Int32)})");
						}




						Int32
						Длина =
						BitConverter.ToInt32
						(
							value:			Содержимое_Файла,
							startIndex:		Смещение
						);

						Смещение += sizeof(Int32);




						if (Длина < 0)
						{
							throw
							new
							Exception($"Длина ({Длина}) < 0");
						}




						if (Содержимое_Файла.Length != sizeof(byte) + sizeof(Int32) + Длина)
						{
							throw
							new
							Exception($"Файловый_Поток.Length ({Файловый_Поток.Length}) != sizeof(byte) + sizeof(Int32) + Длина ({sizeof(byte) + sizeof(Int32) + Длина}). Длина = {Длина}.");
						}

						if (Длина % 2 != 0)
						{
							throw
							new
							Exception($"Длина ({Длина}) % 2 != 0");
						}




						string
						Значение =
						Encoding.Unicode.GetString
						(
							bytes:		Содержимое_Файла,
							index:		Смещение,
							count:		Длина
						);




						return
						Значение;
					}
					else if (Строка_Не_Равна_Null == 0)
					{
						return
						null;
					}
					else
					{
						throw
						new
						Exception($"Неизвестное значение Строка_Не_Равна_Null. Строка_Не_Равна_Null = {Строка_Не_Равна_Null}.");
					}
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

					if (Файловый_Поток.Length < sizeof(byte))
					{
						throw
						new
						Exception($"Файловый_Поток.Length ({Файловый_Поток.Length}) < sizeof(byte) ({sizeof(byte)})");
					}




					byte[]
					Содержимое_Файла =
					new byte[Файловый_Поток.Length];




					await
					Файловый_Поток.Прочитать_Async(Содержимое_Файла);




					Int32
					Смещение = 0;




					byte
					Строка_Не_Равна_Null =
					Содержимое_Файла[Смещение];

					Смещение += sizeof(byte);




					if (Строка_Не_Равна_Null == 1)
					{
						if (Содержимое_Файла.Length < sizeof(byte) + sizeof(Int32))
						{
							throw
							new
							Exception($"Файловый_Поток.Length ({Файловый_Поток.Length}) < sizeof(byte) + sizeof(Int32) ({sizeof(byte) + sizeof(Int32)})");
						}




						Int32
						Длина =
						BitConverter.ToInt32
						(
							value:			Содержимое_Файла,
							startIndex:		Смещение
						);

						Смещение += sizeof(Int32);




						if (Длина < 0)
						{
							throw
							new
							Exception($"Длина ({Длина}) < 0");
						}




						if (Содержимое_Файла.Length != sizeof(byte) + sizeof(Int32) + Длина)
						{
							throw
							new
							Exception($"Файловый_Поток.Length ({Файловый_Поток.Length}) != sizeof(byte) + sizeof(Int32) + Длина ({sizeof(byte) + sizeof(Int32) + Длина}). Длина = {Длина}.");
						}

						if (Длина % 2 != 0)
						{
							throw
							new
							Exception($"Длина ({Длина}) % 2 != 0");
						}




						string
						Значение =
						Encoding.Unicode.GetString
						(
							bytes:		Содержимое_Файла,
							index:		Смещение,
							count:		Длина
						);




						return
						Значение;
					}
					else if (Строка_Не_Равна_Null == 0)
					{
						return
						null;
					}
					else
					{
						throw
						new
						Exception($"Неизвестное значение Строка_Не_Равна_Null. Строка_Не_Равна_Null = {Строка_Не_Равна_Null}.");
					}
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
