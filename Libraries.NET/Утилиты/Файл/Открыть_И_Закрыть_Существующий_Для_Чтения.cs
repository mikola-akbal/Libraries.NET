namespace Утилиты
{
	public
	static
	partial
	class
	Файл
	{
		/// <summary>
		/// Открывает и сразу закрывает существующий файл для чтения.
		/// Возвращает true, если существующий файл успешно открыт.
		/// Возвращает false, если файл не найден.
		/// Выбрасывает исключение в случае нарушения прав доступа.
		/// 
		/// Служит для определения существования файла.
		/// </summary>
		/// 
		/// <param name="Путь">Путь к файлу</param>
		public
		static
		bool
		Открыть_И_Закрыть_Существующий_Для_Чтения(string Путь)
		{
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
					return
					true;
				}
			}
			catch (DirectoryNotFoundException)
			{
				return
				false;
			}
			catch (FileNotFoundException)
			{
				return
				false;
			}
		}
	}
}
