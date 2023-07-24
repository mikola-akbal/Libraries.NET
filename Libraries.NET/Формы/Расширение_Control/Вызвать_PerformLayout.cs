namespace Формы
{
	public
	static
	partial
	class
	Расширение_Control
	{
		/// <summary>
		/// Вызывает PerformLayout() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Вызвать_PerformLayout_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.PerformLayout()
					)
				);
			}
			else
			{
				Control.PerformLayout();
			}
		}
	}
}
