namespace
Формы
{
	/// <summary>
	/// Расширение ProgressBar
	/// </summary>
	public
	static
	class
	Расширение_ProgressBar
	{
		/// <summary>
		/// Получает свойство Value потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		int
		Получить_Свойство_Value_Потоком_Которому_Принадлежит_Элемент_Управления(this ProgressBar ProgressBar)
		{
			if (ProgressBar.InvokeRequired)
			{
				return
				(int)
				ProgressBar.Invoke
				(
					new Func<int>
					(
						()
						=>
						ProgressBar.Value
					)
				);
			}
			else
			{
				return
				ProgressBar.Value;
			}
		}




		/// <summary>
		/// Устанавливает свойство Value потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Установить_Свойство_Value_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this ProgressBar ProgressBar,
			int Значение
		)
		{
			if (ProgressBar.InvokeRequired)
			{
				ProgressBar.Invoke
				(
					new Action
					(
						()
						=>
						ProgressBar.Value =
						Значение
					)
				);
			}
			else
			{
				ProgressBar.Value =
				Значение;
			}
		}
	}
}
