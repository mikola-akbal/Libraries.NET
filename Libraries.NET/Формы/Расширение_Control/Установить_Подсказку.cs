namespace Формы
{
	public
	static
	partial
	class
	Расширение_Control
	{
		/// <remarks>
		/// Вызов потоком, которому принадлежит Элемент Управления
		/// </remarks>
		private
		static
		void
		установить_подсказку
		(
			Control Control,
			string Подсказка
		)
		{
			var Tool_Tip = new ToolTip();

			Tool_Tip.AutoPopDelay = 4 * 1000; // ms - как долго остаётся видимой при неподвижном указателе

			Tool_Tip.InitialDelay = 1000; // ms

			Tool_Tip.ReshowDelay = 500; // ms

			Tool_Tip.ShowAlways = true; // Показывать даже когда окно неактивно

			Tool_Tip.SetToolTip(Control, Подсказка);
		}




		/// <summary>
		/// Устанавливает подсказку потоком, которому принадлежит элемент управления
		/// </summary>
		/// 
		/// <remarks>
		/// Вероятно, следует доделать
		/// </remarks>
		public
		static
		void
		Установить_Подсказку_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this Control Control,
			string Подсказка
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
						установить_подсказку
						(
							Control,
							Подсказка
						)
					)
				);
			}
			else
			{
				установить_подсказку
				(
					Control,
					Подсказка
				);
			}
		}
	}
}
