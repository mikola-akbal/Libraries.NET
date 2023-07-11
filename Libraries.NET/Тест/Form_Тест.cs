namespace Libraries.NET
{
	public
	partial
	class
	Form_Тест : Form
	{
		public
		Form_Тест()
		{
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;
		}




		private
		void
		Button_Выполнить_Click(object sender, EventArgs e)
		{
			Тест();
		}
	}
}
