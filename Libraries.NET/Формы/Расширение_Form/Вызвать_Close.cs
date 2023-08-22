namespace
Формы
{
	public
	static
	partial
	class
	Расширение_Form
	{
		/// <summary>
		/// Вызывает Close() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Вызвать_Close_Потоком_Которому_Принадлежит_Элемент_Управления(this Form Form)
		{
			if (Form.InvokeRequired)
			{
				Form.Invoke
				(
					new Action
					(
						()
						=>
						Form.Close()
					)
				);
			}
			else
			{
				Form.Close();
			}
		}
	}
}
