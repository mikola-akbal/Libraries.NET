namespace Утилиты
{
	public
	static
	partial
	class
	Журнал
	{
		/// <summary>
		/// Файл Журнала
		/// </summary>
		private
		static
		string
		Файл
		{
			get
			{
				return
				$"{Процесс.Текущий.Путь_Исполнимого_Файла}.journal.txt";
			}
		}
	}
}
