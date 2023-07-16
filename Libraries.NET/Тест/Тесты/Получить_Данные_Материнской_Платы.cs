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




						Строитель_Строки.Append($"Коллекция.Count = {Коллекция.Count}\r\n\r\n"); // Коллекция.Count = 1




						foreach (var Строка in Коллекция)
						{
							Строитель_Строки.Append($"Строка.ClassPath = {Строка.ClassPath}\r\n"); // 
							Строитель_Строки.Append($"Строка.Properties.Count = {Строка.Properties.Count}\r\n"); // 
							Строитель_Строки.Append($"Строка.Properties = {Строка.Properties}\r\n"); // 
							Строитель_Строки.Append($"Строка.Qualifiers.Count = {Строка.Qualifiers.Count}\r\n"); // 
							Строитель_Строки.Append($"Строка.Qualifiers = {Строка.Qualifiers}\r\n"); // 
							Строитель_Строки.Append($"Строка.SystemProperties.Count = {Строка.SystemProperties.Count}\r\n"); // 
							Строитель_Строки.Append($"Строка.SystemProperties = {Строка.SystemProperties}\r\n"); // 




							foreach (var Свойство in Строка.Properties)
							{
								Строитель_Строки.Append($"-----------------------------------\r\n");
								Строитель_Строки.Append($"Свойство.Name = {Свойство.Name}\r\n");
								Строитель_Строки.Append($"Свойство.IsArray = {Свойство.IsArray}\r\n");
								Строитель_Строки.Append($"Свойство.IsLocal = {Свойство.IsLocal}\r\n");
								Строитель_Строки.Append($"Свойство.Origin = {Свойство.Origin}\r\n");
								Строитель_Строки.Append($"Свойство.Qualifiers.Count = {Свойство.Qualifiers.Count}\r\n");
								Строитель_Строки.Append($"Свойство.Qualifiers = {Свойство.Qualifiers}\r\n");
								Строитель_Строки.Append($"Свойство.Type = {Свойство.Type}\r\n");
								Строитель_Строки.Append($"Свойство.Value = {Свойство.Value}\r\n");
								Строитель_Строки.Append($"-----------------------------------\r\n");
							}
						}




						Строитель_Строки.Append("\r\nГотово!\r\n");




						TextBox_Сообщения.Text += Строитель_Строки.ToString();
					}
				}
			}
			catch (Exception Исключение)
			{
				TextBox_Сообщения.Text +=
				$"Исключение:\r\nТип = {Исключение.GetType().FullName}\r\nСообщение = {Исключение.Message}\r\n";
			}
		}
	}
}
