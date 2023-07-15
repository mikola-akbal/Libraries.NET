namespace Утилиты
{
	/// <summary>
	/// Расширение Version
	/// </summary>
	public
	static
	class
	Расширение_Version
	{
		/// <summary>
		/// Возвращает Version в виде строки Major.Minor.Revision
		/// </summary>
		public
		static
		string
		В_Строку_Major_Minor_Revision(this Version Version)
		{
			return
			$"{Version.Major}.{Version.Minor}.{Version.Revision}";
		}
	}
}
