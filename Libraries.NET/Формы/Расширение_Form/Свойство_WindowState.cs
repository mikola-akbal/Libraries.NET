namespace Формы
{
	public
	static
	partial
	class
	Расширение_Form
	{
		/// <summary>
		/// Получает свойство WindowState потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		FormWindowState
		Получить_Свойство_WindowState_Потоком_Которому_Принадлежит_Элемент_Управления(this Form Form)
		{
			if (Form.InvokeRequired)
			{
				return
				(FormWindowState)
				Form.Invoke
				(
					new Func<FormWindowState>
					(
						()
						=>
						Form.WindowState
					)
				);
			}
			else
			{
				return
				Form.WindowState;
			}
		}




		/// <summary>
		/// Устанавливает свойство WindowState потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Установить_Свойство_WindowState_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this Form Form,
			FormWindowState Состояние
		)
		{
			if (Form.InvokeRequired)
			{
				Form.Invoke
				(
					new Action
					(
						()
						=>
						Form.WindowState =
						Состояние
					)
				);
			}
			else
			{
				Form.WindowState =
				Состояние;
			}
		}
	}
}
