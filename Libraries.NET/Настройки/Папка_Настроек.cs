using System.IO;
using System.Windows.Forms;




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
	Папка_Настроек
	{
		get
		{
			return
			Path.GetDirectoryName(Application.ExecutablePath) + "\\Settings";
		}
	}
}
