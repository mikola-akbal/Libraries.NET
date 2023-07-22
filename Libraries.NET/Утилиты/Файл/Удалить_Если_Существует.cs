namespace Утилиты
{
	public
	static
	partial
	class
	Файл
	{
		/// <summary>
		/// Удаляет файл, если он существует
		/// </summary>
		/// 
		/// <param name="Путь">Путь к файлу</param>
		public
		static
		void
		Удалить_Если_Существует(string Путь)
		{
			try
			{
				File.Delete(Путь);
			}
			catch (DirectoryNotFoundException) { }
			catch (FileNotFoundException) { }
		}
	}
}
