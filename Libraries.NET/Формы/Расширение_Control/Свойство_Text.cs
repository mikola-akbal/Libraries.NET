namespace
Формы
{
	public
	static
	partial
	class
	Расширение_Control
	{
		/// <summary>
		/// Получает свойство Text потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		string
		Получить_Свойство_Text_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				return
				(string)
				Control.Invoke
				(
					new Func<string>
					(
						()
						=>
						Control.Text
					)
				);
			}
			else
			{
				return
				Control.Text;
			}
		}




		/// <summary>
		/// Устанавливает свойство Text потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Установить_Свойство_Text_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this Control Control,
			string Текст
		)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.Text =
						Текст
					)
				);
			}
			else
			{
				Control.Text =
				Текст;
			}
		}
	}
}
