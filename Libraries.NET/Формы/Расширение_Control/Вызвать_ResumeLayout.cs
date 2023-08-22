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
		/// Вызывает ResumeLayout() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Вызвать_ResumeLayout_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.ResumeLayout()
					)
				);
			}
			else
			{
				Control.ResumeLayout();
			}
		}




		/// <summary>
		/// Вызывает ResumeLayout() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Вызвать_ResumeLayout_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this Control Control,
			bool performLayout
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
						Control.ResumeLayout(performLayout)
					)
				);
			}
			else
			{
				Control.ResumeLayout(performLayout);
			}
		}
	}
}
