namespace Утилиты
{
	/// <summary>
	/// Файл
	/// </summary>
	public
	static
	class
	Файл
	{
		/// <summary>
		/// Удаляет файл, если он существует
		/// </summary>
		/// 
		/// <param name="Путь">Путь к Файлу</param>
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
