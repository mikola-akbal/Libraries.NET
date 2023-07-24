namespace Формы
{
	public
	static
	partial
	class
	Расширение_TabControl
	{
		/// <summary>
		/// Вызывает Remove() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Вызвать_Remove_Потоком_Которому_Принадлежит_Элемент_Управления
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
						TabControl.TabPages.Remove(Закладка)
					)
				);
			}
			else
			{
				TabControl.TabPages.Remove(Закладка);
			}
		}
	}
}
