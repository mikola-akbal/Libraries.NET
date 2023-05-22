using System.IO;




namespace Утилиты
{
	/// <summary>
	/// Файл
	/// </summary>
	public static class Файл
	{
		/// <summary>
		/// Удаляет Файл, если он существует
		/// </summary>
		/// 
		/// <param name="Файл">Путь к Файлу</param>
		public
		static
		void
		Удалить_Если_Существует(string Файл)
		{
			try
			{
				if (File.Exists(Файл))
				{
					File.Delete(Файл);
				}
			}

			catch (DirectoryNotFoundException) { }
			catch (FileNotFoundException) { }
		}
	}
}
