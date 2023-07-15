using System.Management;
using System.Text;




namespace Libraries.NET
{
	public
	partial
	class
	Form_Тест
	{
		private
		void
		Получить_Данные_Материнской_Платы()
		{
			try
			{
				TextBox_Сообщения.Text = "Получить_Данные_Материнской_Платы\r\n\r\n";




				using
				(
					var
					Искатель =
					new ManagementObjectSearcher("SELECT * FROM Win32_BaseBoard")
				)
				{
					using
					(
						var
						Коллекция =
						Искатель.Get()
					)
					{
						var
						Строитель_Строки =
						new StringBuilder();




						foreach (var Объект in Коллекция)
						{ 
							foreach (var Свойство in Объект.Properties)
							{
								Строитель_Строки.Append($"{Свойство.Name} = {Свойство.Value}\r\n");
							}
						}




						Строитель_Строки.Append("\r\nГотово!\r\n");




						TextBox_Сообщения.Text += Строитель_Строки.ToString();
					}
				}
			}
			catch (Exception Исключение)
			{
				TextBox_Сообщения.Text += $"Исключение:\r\nТип = {Исключение.GetType().FullName}\r\nСообщение = {Исключение.Message}\r\n";
			}
		}
	}
}
