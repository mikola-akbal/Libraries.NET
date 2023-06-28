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
	/// Синхронно сохраняет настройку Int32
	/// </summary>
	/// 
	/// <param name="Настройка">Имя Настройки</param>
	/// <param name="Значение">Значение Настройки</param>
	public
	static
	void
	Сохранить_Int32
	(
		string Настройка,
		Int32 Значение
	)
	{
		if (string.IsNullOrWhiteSpace(Настройка))
		{
			throw
			new
			Exception($"Имя Настройки равно null, или равно пустой строке, или равно строке, состоящей только из пробельных символов");
		}




		if (Directory.Exists(Папка_Настроек) == false)
		{
			Directory.CreateDirectory(Папка_Настроек);
		}




		string
		Путь =
		$"{Папка_Настроек}\\{Настройка}";




		byte[]
		Байты_Значения =
		BitConverter.GetBytes(Значение);




		using
		(
			var
			Файловый_Поток =
			new FileStream
			(
				path:			Путь,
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
	/// <param name="Настройка">Имя Настройки</param>
	/// <param name="Значение">Значение Настройки</param>
	public
	static
	async
	Task
	Сохранить_Int32_Async
	(
		string Настройка,
		Int32 Значение
	)
	{
		if (string.IsNullOrWhiteSpace(Настройка))
		{
			throw
			new
			Exception($"Имя Настройки равно null, или равно пустой строке, или равно строке, состоящей только из пробельных символов");
		}




		if (Directory.Exists(Папка_Настроек) == false)
		{
			Directory.CreateDirectory(Папка_Настроек);
		}




		string
		Путь =
		$"{Папка_Настроек}\\{Настройка}";




		byte[]
		Байты_Значения =
		BitConverter.GetBytes(Значение);




		using
		(
			var
			Файловый_Поток =
			new FileStream
			(
				path:			Путь,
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
