namespace Формы
{
	/// <summary>
	/// Расширение DateTimePicker
	/// </summary>
	public
	static
	class
	Расширение_DateTimePicker
	{
		/// <summary>
		/// Получает свойство Value потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		DateTime
		Получить_Свойство_Value_Потоком_Которому_Принадлежит_Элемент_Управления(this DateTimePicker DateTimePicker)
		{
			if (DateTimePicker.InvokeRequired)
			{
				return
				(DateTime)
				DateTimePicker.Invoke
				(
					new Func<DateTime>
					(
						()
						=>
						DateTimePicker.Value
					)
				);
			}
			else
			{
				return
				DateTimePicker.Value;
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
			this DateTimePicker DateTimePicker,
			DateTime Значение
		)
		{
			if (DateTimePicker.InvokeRequired)
			{
				DateTimePicker.Invoke
				(
					new Action
					(
						()
						=>
						DateTimePicker.Value =
						Значение
					)
				);
			}
			else
			{
				DateTimePicker.Value =
				Значение;
			}
		}
	}
}
