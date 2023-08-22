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
		/// Получает свойство Enabled потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		bool
		Получить_Свойство_Enabled_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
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
						Control.Enabled
					)
				);
			}
			else
			{
				return
				Control.Enabled;
			}
		}




		/// <summary>
		/// Устанавливает свойство Enabled потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Установить_Свойство_Enabled_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this Control Control,
			bool Доступность
		)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.Enabled =
						Доступность
					)
				);
			}
			else
			{
				Control.Enabled =
				Доступность;
			}
		}
	}
}
