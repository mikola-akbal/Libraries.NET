namespace
Криптография
{
	public
	partial
	class
	Сертификат
	{
		public
		partial
		class
		Атрибуты_
		{
			/// <summary>
			/// Возвращает Атрибут с указанным именем.
			/// Возвращает null, если Атрибута с таким именем среди Атрибутов нет.
			/// </summary>
			/// 
			/// <param name="Имя">
			/// Имя Атрибута, должно быть не равно null
			/// </param>
			public
			Атрибут
			Получить(string Имя)
			{
				if (Имя == null)
				{
					throw
					new
					ArgumentNullException("Имя == null");
				}




				foreach (var Атрибут in Атрибуты)
				{
					if (Атрибут.Имя == Имя)
					{
						return
						Атрибут;
					}
				}




				return
				null;
			}
		}
	}
}
