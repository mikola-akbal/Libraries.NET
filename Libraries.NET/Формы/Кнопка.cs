namespace
Формы
{
	/// <summary>
	/// Кнопка
	/// </summary>
	public
	class
	Кнопка : Button
	{
		/// <summary>
		/// Вызывает OnMouseWheel(MouseEventArgs) - Вызов любым потоком
		/// </summary>
		public
		void
		Вызвать_Mouse_Wheel(MouseEventArgs MouseEventArgs)
		{
			if (InvokeRequired)
			{
				Invoke(new Action<Кнопка, MouseEventArgs>((Кнопка, mouse_event_args) => Кнопка.OnMouseWheel(mouse_event_args)), this, MouseEventArgs);
			}
			else
			{
				OnMouseWheel(MouseEventArgs);
			}
		}




		/// <summary>
		/// Вызывает OnMouseDown(MouseEventArgs) - Вызов любым потоком
		/// </summary>
		/// <param name="MouseEventArgs"></param>
		public
		void
		Вызвать_Mouse_Down(MouseEventArgs MouseEventArgs)
		{
			if (InvokeRequired)
			{
				Invoke(new Action<Кнопка, MouseEventArgs>((Кнопка, mouse_event_args) => Кнопка.OnMouseDown(mouse_event_args)), this, MouseEventArgs);
			}
			else
			{
				OnMouseDown(MouseEventArgs);
			}
		}




		/// <summary>
		/// Вызывает OnMouseMove(MouseEventArgs) - Вызов любым потоком
		/// </summary>
		/// <param name="MouseEventArgs"></param>
		public
		void
		Вызвать_Mouse_Move(MouseEventArgs MouseEventArgs)
		{
			if (InvokeRequired)
			{
				Invoke(new Action<Кнопка, MouseEventArgs>((Кнопка, mouse_event_args) => Кнопка.OnMouseMove(mouse_event_args)), this, MouseEventArgs);
			}
			else
			{
				OnMouseMove(MouseEventArgs);
			}
		}




		/// <summary>
		/// Вызывает OnMouseUp(MouseEventArgs) - Вызов любым потоком
		/// </summary>
		/// <param name="MouseEventArgs"></param>
		public
		void
		Вызвать_Mouse_Up(MouseEventArgs MouseEventArgs)
		{
			if (InvokeRequired)
			{
				Invoke(new Action<Кнопка, MouseEventArgs>((Кнопка, mouse_event_args) => Кнопка.OnMouseUp(mouse_event_args)), this, MouseEventArgs);
			}
			else
			{
				OnMouseUp(MouseEventArgs);
			}
		}
	}
}
