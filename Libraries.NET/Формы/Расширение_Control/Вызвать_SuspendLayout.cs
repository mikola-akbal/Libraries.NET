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
		/// Вызывает SuspendLayout() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Вызвать_SuspendLayout_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.SuspendLayout()
					)
				);
			}
			else
			{
				Control.SuspendLayout();
			}
		}
	}
}
