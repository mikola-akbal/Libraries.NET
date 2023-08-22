namespace
Libraries.NET
{
	internal
	static
	class
	Программа
	{
		/// <summary>
		/// Главная точка входа для приложения
		/// </summary>
		[STAThread]
		static
		void
		Main()
		{
			// To customize application configuration such as set high DPI settings or default font,
			// see https://aka.ms/applicationconfiguration.

			ApplicationConfiguration.Initialize();

			Application.Run(new Form_Тест());
		}
	}
}
