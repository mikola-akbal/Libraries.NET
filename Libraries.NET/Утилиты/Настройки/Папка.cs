using System.IO;
using System.Windows.Forms;




namespace Утилиты
{
	public
	static
	partial
	class
	Настройки
	{
		/// <summary>
		/// Возвращает папку Настроек (без слэша на конце)
		/// </summary>
		private
		static
		string
		Папка
		{
			get
			{
				return
				Path.GetDirectoryName(Application.ExecutablePath) + "\\Settings";
			}
		}
	}
}
