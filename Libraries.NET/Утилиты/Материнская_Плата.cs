using System.Management;
using System.Text;




namespace Утилиты
{
	/// <summary>
	/// Материнская плата
	/// </summary>
	public
	static
	class
	Материнская_Плата
	{
		private
		static
		string
		производитель =
		null;




		/// <summary>
		/// Производитель материнской платы
		/// </summary>
		public
		static
		string
		Производитель
		{
			get
			{
				if (производитель == null)
				{
					Получить_Данные();




					if (производитель == null)
					{
						throw
						new
						Exception("производитель == null");
					}
				}




				return
				производитель;
			}
		}




		private
		static
		string
		продукт =
		null;




		/// <summary>
		/// Продукт материнской платы
		/// </summary>
		public
		static
		string
		Продукт
		{
			get
			{
				if (продукт == null)
				{
					Получить_Данные();




					if (продукт == null)
					{
						throw
						new
						Exception("продукт == null");
					}
				}




				return
				продукт;
			}
		}




		private
		static
		string
		серийный_номер =
		null;




		/// <summary>
		/// Серийный номер материнской платы
		/// </summary>
		public
		static
		string
		Серийный_Номер
		{
			get
			{
				if (серийный_номер == null)
				{
					Получить_Данные();




					if (серийный_номер == null)
					{
						throw
						new
						Exception("серийный_номер == null");
					}
				}




				return
				серийный_номер;
			}
		}




		/// <summary>
		/// Получает данные материнское платы
		/// </summary>
		private
		static
		void
		Получить_Данные()
		{
			using
			(
				var
				Искатель =
				new ManagementObjectSearcher("SELECT Manufacturer, Product, SerialNumber FROM Win32_BaseBoard")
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
	}
}
