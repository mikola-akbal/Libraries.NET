using System.Management;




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
		/// Получает данные материнской платы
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
					if (Коллекция.Count != 1)
					{
						throw
						new
						Exception($"Должна быть только одна строка - материнская плата только одна. Коллекция.Count = {Коллекция.Count}.");
					}




					using (var Перечислитель = Коллекция.GetEnumerator())
					{
						if (Перечислитель.MoveNext() == false)
						{
							throw
							new
							Exception("Перечислитель.MoveNext() == false");
						}




						var
						Строка =
						Перечислитель.Current;




						object
						Manufacturer =
						Строка.GetPropertyValue("Manufacturer");




						if (Manufacturer != null)
						{
							if ((Manufacturer is String) == false)
							{
								throw
								new
								Exception("(Manufacturer is String) == false");
							}




							производитель =
							Manufacturer as String;
						}
						// Manufacturer == null
						else
						{
							производитель =
							String.Empty;
						}




						object
						Product =
						Строка.GetPropertyValue("Product");




						if (Product != null)
						{
							if ((Product is String) == false)
							{
								throw
								new
								Exception("(Product is String) == false");
							}




							продукт =
							Product as String;
						}
						// Product == null
						else
						{
							продукт =
							String.Empty;
						}




						object
						SerialNumber =
						Строка.GetPropertyValue("SerialNumber");




						if (SerialNumber != null)
						{
							if ((SerialNumber is String) == false)
							{
								throw
								new
								Exception("(SerialNumber is String) == false");
							}




							серийный_номер =
							SerialNumber as String;
						}
						// SerialNumber == null
						else
						{
							серийный_номер =
							String.Empty;
						}
					}
				}
			}
		}
	}
}
