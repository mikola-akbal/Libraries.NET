namespace
Формы
{
	/// <summary>
	/// Расширение CheckBox
	/// </summary>
	public
	static
	class
	Расширение_CheckBox
	{
		/// <summary>
		/// Получает свойство Checked потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		bool
		Получить_Свойство_Checked_Потоком_Которому_Принадлежит_Элемент_Управления(this CheckBox CheckBox)
		{
			if (CheckBox.InvokeRequired)
			{
				return
				(bool)
				CheckBox.Invoke
				(
					new Func<bool>
					(
						()
						=>
						CheckBox.Checked
					)
				);
			}
			else
			{
				return
				CheckBox.Checked;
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
			this CheckBox CheckBox,
			bool Установленность
		)
		{
			if (CheckBox.InvokeRequired)
			{
				CheckBox.Invoke
				(
					new Action
					(
						()
						=>
						CheckBox.Checked =
						Установленность
					)
				);
			}
			else
			{
				CheckBox.Checked =
				Установленность;
			}
		}
	}
}
