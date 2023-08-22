namespace
Формы
{
	/// <summary>
	/// Расширение RadioButton
	/// </summary>
	public
	static
	class
	Расширение_RadioButton
	{
		/// <summary>
		/// Получает свойство Checked потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		bool
		Получить_Свойство_Checked_Потоком_Которому_Принадлежит_Элемент_Управления(this RadioButton RadioButton)
		{
			if (RadioButton.InvokeRequired)
			{
				return
				(bool)
				RadioButton.Invoke
				(
					new Func<bool>
					(
						()
						=>
						RadioButton.Checked
					)
				);
			}
			else
			{
				return
				RadioButton.Checked;
			}
		}




		/// <summary>
		/// Устанавливает свойство Checked потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Установить_Свойство_Checked_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this RadioButton RadioButton,
			bool Выбранность
		)
		{
			if (RadioButton.InvokeRequired)
			{
				RadioButton.Invoke
				(
					new Action
					(
						()
						=>
						RadioButton.Checked =
						Выбранность
					)
				);
			}
			else
			{
				RadioButton.Checked =
				Выбранность;
			}
		}
	}
}
