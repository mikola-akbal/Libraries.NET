using System;
using System.IO;
using System.Threading.Tasks;
using Утилиты;




public
static
partial
class
Настройки
{
	/// <summary>
	/// Синхронно читает настройку Int32, и возвращает её значение.
	/// Если Настройка отсутствует, возвращает null.
	/// </summary>
	/// 
	/// <param name="Настройка">Имя Настройки</param>
	public
	static
	Int32?
	Прочитать_Int32(string Настройка)
	{
		if (string.IsNullOrWhiteSpace(Настройка))
		{
			throw
			new
			Exception($"Настройка равна null, или равна пустой строке, или равна строке, состоящей только из пробельных символов");
		}




		string
		Путь =
		$"{Папка_Настроек}\\{Настройка}";




		try
		{
			using
			(
				var
				Файловый_Поток =
				new FileStream
				(
					path:			Путь,
					mode:			FileMode.Open,
					access:			FileAccess.Read,
					share:			FileShare.Read,
					bufferSize:		4096
				)
			)
			{
				if (Файловый_Поток.Length != sizeof(Int32))
				{
					throw
					new
					Exception($"Файловый_Поток.Length ({Файловый_Поток.Length}) != sizeof(Int32)");
				}




				byte[]
				Байты_Значения =
				new byte[sizeof(Int32)];




				Файловый_Поток.Прочитать(Байты_Значения);




				return
				BitConverter.ToInt32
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
	/// Асинхронно читает настройку Int32, и возвращает её значение.
	/// Если Настройка отсутствует, возвращает null.
	/// </summary>
	/// 
	/// <param name="Настройка">Имя Настройки</param>
	public
	static
	async
	Task<Int32?>
	Прочитать_Int32_Async(string Настройка)
	{
		if (string.IsNullOrWhiteSpace(Настройка))
		{
			throw
			new
			Exception($"Настройка равна null, или равна пустой строке, или равна строке, состоящей только из пробельных символов");
		}




		string
		Путь =
		$"{Папка_Настроек}\\{Настройка}";




		try
		{
			using
			(
				var
				Файловый_Поток =
				new FileStream
				(
					path:			Путь,
					mode:			FileMode.Open,
					access:			FileAccess.Read,
					share:			FileShare.Read,
					bufferSize:		4096
				)
			)
			{
				if (Файловый_Поток.Length != sizeof(Int32))
				{
					throw
					new
					Exception($"Файловый_Поток.Length ({Файловый_Поток.Length}) != sizeof(Int32)");
				}




				byte[]
				Байты_Значения =
				new byte[sizeof(Int32)];




				await
				Файловый_Поток.Прочитать_Async(Байты_Значения);




				return
				BitConverter.ToInt32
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
