namespace
Формы
{
	public
	static
	partial
	class
	Расширение_TabControl
	{
		/// <summary>
		/// Получает свойство SelectedTab потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		TabPage
		Получить_Свойство_SelectedTab_Потоком_Которому_Принадлежит_Элемент_Управления(this TabControl TabControl)
		{
			if (TabControl.InvokeRequired)
			{
				return
				(TabPage)
				TabControl.Invoke
				(
					new Func<TabPage>
					(
						()
						=>
						TabControl.SelectedTab
					)
				);
			}
			else
			{
				return
				TabControl.SelectedTab;
			}
		}




		/// <summary>
		/// Устанавливает свойство SelectedTab потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Установить_Свойство_SelectedTab_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this TabControl TabControl,
			TabPage Закладка
		)
		{
			if (TabControl.InvokeRequired)
			{
				TabControl.Invoke
				(
					new Action
					(
						()
						=>
						TabControl.SelectedTab =
						Закладка
					)
				);
			}
			else
			{
				TabControl.SelectedTab =
				Закладка;
			}
		}
	}
}
