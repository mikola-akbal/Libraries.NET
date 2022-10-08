using System;
using System.Windows.Forms;

namespace Формы
{
	/// <summary>
	/// Расширение DateTimePicker
	/// </summary>
	public static class Расширение_DateTimePicker
	{
		/// <summary>
		/// Возвращает значение DateTimePicker
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public static DateTime Значение(this DateTimePicker DateTimePicker)
		{
			if (DateTimePicker.InvokeRequired)
			{
				return (DateTime)DateTimePicker.Invoke(new Func<DateTime>(() => DateTimePicker.Value));
			}
			else
			{
				return DateTimePicker.Value;
			}
		}




		/// <summary>
		/// Задаёт значение DateTimePicker
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public static void Значение(this DateTimePicker DateTimePicker, DateTime Значение)
		{
			if (DateTimePicker.InvokeRequired)
			{
				DateTimePicker.Invoke(new Action(() => DateTimePicker.Value = Значение));
			}
			else
			{
				DateTimePicker.Value = Значение;
			}
		}
	}
}
