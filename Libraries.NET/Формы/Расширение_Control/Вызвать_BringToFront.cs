namespace Формы
{
	public
	static
	partial
	class
	Расширение_Control
	{
		/// <summary>
		/// Вызывает BringToFront() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Вызвать_BringToFront_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.BringToFront()
					)
				);
			}
			else
			{
				Control.BringToFront();
			}
		}
	}
}
