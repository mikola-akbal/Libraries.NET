using System;
using System.Windows.Forms;

namespace Формы
{
	/// <summary>
	/// Расширение ComboBox
	/// </summary>
	public static class Расширение_ComboBox
	{
		/// <summary>
		/// Возвращает выбранный элемент ComboBox-а
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public static object Выбранный_Элемент(this ComboBox ComboBox)
		{
			if (ComboBox.InvokeRequired)
			{
				return ComboBox.Invoke(new Func<object>(() => ComboBox.SelectedItem));
			}
			else
			{
				return ComboBox.SelectedItem;
			}
		}




		/// <summary>
		/// Задаёт выбранный элемент ComboBox-а
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public static void Выбранный_Элемент(this ComboBox ComboBox, object Элемент)
		{
			if (ComboBox.InvokeRequired)
			{
				ComboBox.Invoke(new Action(() => ComboBox.SelectedItem = Элемент));
			}
			else
			{
				ComboBox.SelectedItem = Элемент;
			}
		}
	}
}
