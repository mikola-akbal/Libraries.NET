using System;
using System.Windows.Forms;

namespace Формы
{
	/// <summary>
	/// Панель
	/// </summary>
	public class Панель : Panel
	{
		/// <summary>
		/// Вызывает OnMouseWheel(MouseEventArgs) - Вызов любым потоком
		/// </summary>
		/// <param name="MouseEventArgs"></param>
		public void Вызвать_Mouse_Wheel(MouseEventArgs MouseEventArgs)
		{
			if (InvokeRequired)
			{
				Invoke(new Action<Панель, MouseEventArgs>((Панель, mouse_event_args) => Панель.OnMouseWheel(mouse_event_args)), this, MouseEventArgs);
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
		public void Вызвать_Mouse_Down(MouseEventArgs MouseEventArgs)
		{
			if (InvokeRequired)
			{
				Invoke(new Action<Панель, MouseEventArgs>((Панель, mouse_event_args) => Панель.OnMouseDown(mouse_event_args)), this, MouseEventArgs);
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
		public void Вызвать_Mouse_Move(MouseEventArgs MouseEventArgs)
		{
			if (InvokeRequired)
			{
				Invoke(new Action<Панель, MouseEventArgs>((Панель, mouse_event_args) => Панель.OnMouseMove(mouse_event_args)), this, MouseEventArgs);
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
		public void Вызвать_Mouse_Up(MouseEventArgs MouseEventArgs)
		{
			if (InvokeRequired)
			{
				Invoke(new Action<Панель, MouseEventArgs>((Панель, mouse_event_args) => Панель.OnMouseUp(mouse_event_args)), this, MouseEventArgs);
			}
			else
			{
				OnMouseUp(MouseEventArgs);
			}
		}
	}
}
