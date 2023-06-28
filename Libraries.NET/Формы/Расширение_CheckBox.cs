using System;
using System.Windows.Forms;




namespace Формы
{
	/// <summary>
	/// Расширение CheckBox
	/// </summary>
	public static class Расширение_CheckBox
	{
		/// <summary>
		/// Возвращает значение, указывающее установлен ли CheckBox
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		bool
		Установленность(this CheckBox CheckBox)
		{
			if (CheckBox.InvokeRequired)
			{
				return (bool)CheckBox.Invoke(new Func<bool>(() => CheckBox.Checked));
			}
			else
			{
				return CheckBox.Checked;
			}
		}




		/// <summary>
		/// Задаёт значение, указывающее установлен ли CheckBox
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		void
		Установленность
		(
			this CheckBox CheckBox,
			bool Установленность
		)
		{
			if (CheckBox.InvokeRequired)
			{
				CheckBox.Invoke(new Action(() => CheckBox.Checked = Установленность));
			}
			else
			{
				CheckBox.Checked = Установленность;
			}
		}
	}
}
