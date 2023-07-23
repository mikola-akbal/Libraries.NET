namespace Формы
{
	/// <summary>
	/// Расширение ComboBox
	/// </summary>
	public
	static
	class
	Расширение_ComboBox
	{
		/// <summary>
		/// Получает свойство SelectedItem потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		object
		Получить_Свойство_SelectedItem_Потоком_Которому_Принадлежит_Элемент_Управления(this ComboBox ComboBox)
		{
			if (ComboBox.InvokeRequired)
			{
				return
				ComboBox.Invoke
				(
					new Func<object>
					(
						()
						=>
						ComboBox.SelectedItem
					)
				);
			}
			else
			{
				return
				ComboBox.SelectedItem;
			}
		}




		/// <summary>
		/// Устанавливает свойство SelectedItem потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Установить_Свойство_SelectedItem_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this ComboBox ComboBox,
			object Элемент
		)
		{
			if (ComboBox.InvokeRequired)
			{
				ComboBox.Invoke
				(
					new Action
					(
						()
						=>
						ComboBox.SelectedItem =
						Элемент
					)
				);
			}
			else
			{
				ComboBox.SelectedItem =
				Элемент;
			}
		}
	}
}
