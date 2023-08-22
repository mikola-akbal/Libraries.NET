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
		/// Вызывает Add() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Вызвать_Add_Потоком_Которому_Принадлежит_Элемент_Управления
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
						TabControl.TabPages.Add(Закладка)
					)
				);
			}
			else
			{
				TabControl.TabPages.Add(Закладка);
			}
		}
	}
}
