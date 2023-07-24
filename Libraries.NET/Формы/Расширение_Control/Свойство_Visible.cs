namespace Формы
{
	public
	static
	partial
	class
	Расширение_Control
	{
		/// <summary>
		/// Получает свойство Visible потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		bool
		Получить_Свойство_Visible_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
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
						Control.Visible
					)
				);
			}
			else
			{
				return
				Control.Visible;
			}
		}




		/// <summary>
		/// Устанавливает свойство Visible потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Установить_Свойство_Visible_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this Control Control,
			bool Видимость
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
						Control.Visible =
						Видимость
					)
				);
			}
			else
			{
				Control.Visible =
				Видимость;
			}
		}
	}
}
