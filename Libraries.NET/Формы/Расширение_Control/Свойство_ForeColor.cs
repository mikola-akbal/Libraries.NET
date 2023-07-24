namespace Формы
{
	public
	static
	partial
	class
	Расширение_Control
	{
		/// <summary>
		/// Получает свойство ForeColor потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		Color
		Получить_Свойство_ForeColor_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				return
				(Color)
				Control.Invoke
				(
					new Func<Color>
					(
						()
						=>
						Control.ForeColor
					)
				);
			}
			else
			{
				return
				Control.ForeColor;
			}
		}




		/// <summary>
		/// Устанавливает свойство ForeColor потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Установить_Свойство_ForeColor_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this Control Control,
			Color Цвет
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
						Control.ForeColor =
						Цвет
					)
				);
			}
			else
			{
				Control.ForeColor =
				Цвет;
			}
		}
	}
}
