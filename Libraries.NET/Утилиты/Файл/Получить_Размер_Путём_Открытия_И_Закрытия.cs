namespace Утилиты
{
	public
	static
	partial
	class
	Файл
	{
		/// <summary>
		/// Получает размер файла путём открытия и закрытия.
		/// 
		/// Если файл не существует, или в случае нарушения прав доступа, выбрасывает исключение.
		/// </summary>
		/// 
		/// <param name="Путь">Путь к файлу</param>
		public
		static
		Int64
		Получить_Размер_Путём_Открытия_И_Закрытия(string Путь)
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
					share:			FileShare.Read | FileShare.Write | FileShare.Delete,
					bufferSize:		4096
				)
			)
			{
				return
				Файловый_Поток.Length;
			}
		}
	}
}
