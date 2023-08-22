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
			/// Возвращает bool - содержат ли Атрибуты Атрибут с указанным именем
			/// </summary>
			/// 
			/// <param name="Имя">
			/// Имя Атрибута, должно быть не равно null
			/// </param>
			public
			bool
			Содержат(string Имя)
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
						true;
					}
				}




				return
				false;
			}
		}
	}
}
