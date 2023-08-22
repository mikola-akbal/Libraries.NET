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
		/// Вызывает Focus() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		bool
		Вызвать_Focus_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				return
				(bool)
				Control.Invoke
				(
					new Func<bool>
					(
						()
						=>
						Control.Focus()
					)
				);
			}
			else
			{
				return
				Control.Focus();
			}
		}
	}
}
