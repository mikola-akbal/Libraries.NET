using System;
using System.Windows.Forms;

namespace Формы
{
	/// <summary>
	/// Расширение RadioButton
	/// </summary>
	public static class Расширение_RadioButton
	{
		/// <summary>
		/// Возвращает значение, указывающее выбран ли RadioButton
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public static bool Выбранность(this RadioButton RadioButton)
		{
			if (RadioButton.InvokeRequired)
			{
				return (bool)RadioButton.Invoke(new Func<bool>(() => RadioButton.Checked));
			}
			else
			{
				return RadioButton.Checked;
			}
		}




		/// <summary>
		/// Задаёт значение, указывающее выбран ли RadioButton
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public static void Выбранность(this RadioButton RadioButton, bool Выбранность)
		{
			if (RadioButton.InvokeRequired)
			{
				RadioButton.Invoke(new Action(() => RadioButton.Checked = Выбранность));
			}
			else
			{
				RadioButton.Checked = Выбранность;
			}
		}
	}
}
