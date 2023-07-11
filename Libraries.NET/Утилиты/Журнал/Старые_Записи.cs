using System;
using System.IO;
using System.Text;




namespace Утилиты
{
	public
	static
	partial
	class
	Журнал
	{
		/// <summary>
		/// Старые записи
		/// </summary>
		private
		static
		class
		Старые_Записи
		{
			public
			static
			void
			Если_Файл_Слишком_Большой_Удалить()
			{
				Int64
				Длина;




				using
				(
					var
					Файловый_Поток =
					new FileStream
					(
						path:			Файл,
						mode:			FileMode.OpenOrCreate,
						access:			FileAccess.Write,
						share:			FileShare.Read,
						bufferSize:		4096
					)
				)
				{
					Длина =
					Файловый_Поток.Length;
				}




				if (Длина > Максимальная_Длина_Файла)
				{
					Удалить();
				}
			}




			private
			static
			void
			Удалить()
			{
				using
				(
					var
					Файловый_Поток =
					new FileStream
					(
						path:			Файл,
						mode:			FileMode.Open,
						access:			FileAccess.ReadWrite,
						share:			FileShare.Read,
						bufferSize:		4096
					)
				)
				{
					if (Файловый_Поток.Length <= Максимальная_Длина_Файла)
					{
						return;
					}




					const
					Int64
					Длина_Буфера_В_Байтах =
					Максимальная_Длина_Файла / 2;




					byte[]
					Буфер =
					new byte[Длина_Буфера_В_Байтах];




					Файловый_Поток.Position =
					Файловый_Поток.Length - Длина_Буфера_В_Байтах;




					int
					Прочитано_Байт =
					Файловый_Поток.Прочитать(Буфер);




					if (Прочитано_Байт < Буфер.Length)
					{
						Буфер =
						Буфер.Подмассив
						(
							Смещение:	0,
							Длина:		Прочитано_Байт
						);
					}
					else if (Прочитано_Байт > Буфер.Length)
					{
						throw
						new
						Exception($"Прочитано_Байт ({Прочитано_Байт}) > Буфер.Length ({Буфер.Length}) - так быть не должно");
					}




					int
					Смещение_На_Границу_Символа_Uni_8 =
					Найти_Границу_Символа_Uni_8(Буфер);




					Файловый_Поток.SetLength(0);

					Файловый_Поток.Записать(Маркер_Кодировки_Uni_8);

					Файловый_Поток.Write
					(
						buffer:		Буфер,
						offset:		Смещение_На_Границу_Символа_Uni_8,
						count:		Буфер.Length - Смещение_На_Границу_Символа_Uni_8
					);
				}
			}




			private
			static
			int
			Найти_Границу_Символа_Uni_8(byte[] Буфер)
			{
				if (Буфер == null)
				{
					throw
					new
					ArgumentNullException("Буфер == null");
				}

				if (Буфер.Length == 0)
				{
					throw
					new
					ArgumentOutOfRangeException("Буфер.Length == 0");
				}




				for (int Смещение = 0; Смещение < Буфер.Length; Смещение++)
				{
					byte
					Байт =
					Буфер[Смещение];




					/*
						| Байтов | Значащих бит | Схема                               |
						---------------------------------------------------------------
						|   1    |       7      | 0xxxxxxx                            |
						|   2    |      11      | 110xxxxx 10xxxxxx                   |
						|   3    |      16      | 1110xxxx 10xxxxxx 10xxxxxx          |
						|   4    |      21      | 11110xxx 10xxxxxx 10xxxxxx 10xxxxxx |

					*/




					// Однобайтовый:
					// 
					// 0xxxxxxx
					// 10000000 = 0x80
					// --------
					// 00000000 = 0x00
					if ((Байт & 0x80) == 0x00)
					{
						return
						Смещение;
					}
					// Первый байт двухбайтового:
					// 
					// 110xxxxx
					// 11100000 = 0xE0
					// --------
					// 11000000 = 0xC0
					else if ((Байт & 0xE0) == 0xC0)
					{
						return
						Смещение;
					}
					// Первый байт трёхбайтового:
					// 
					// 1110xxxx
					// 11110000 = 0xF0
					// --------
					// 11100000 = 0xE0
					else if ((Байт & 0xF0) == 0xE0)
					{
						return
						Смещение;
					}
					// Первый байт четырёхбайтового:
					// 
					// 11110xxx
					// 11111000 = 0xF8
					// --------
					// 11110000 = 0xF0
					else if ((Байт & 0xF8) == 0xF0)
					{
						return
						Смещение;
					}
				}




				throw
				new
				Exception("Первый байт символа UTF-8 не найден");
			}
		}




		/// <summary>
		/// Максимальная длина Файла Журнала
		/// </summary>
		private
		const
		Int64
		Максимальная_Длина_Файла =
		1024 * 1024;
	}
}
