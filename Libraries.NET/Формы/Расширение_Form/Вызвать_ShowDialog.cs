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
		/// Вызывает ShowDialog() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		DialogResult
		Вызвать_ShowDialog_Потоком_Которому_Принадлежит_Элемент_Управления(this Form Form)
		{
			if (Form.InvokeRequired)
			{
				return
				(DialogResult)
				Form.Invoke
				(
					new Func<DialogResult>
					(
						()
						=>
						Form.ShowDialog()
					)
				);
			}
			else
			{
				return
				Form.ShowDialog();
			}
		}
	}
}
