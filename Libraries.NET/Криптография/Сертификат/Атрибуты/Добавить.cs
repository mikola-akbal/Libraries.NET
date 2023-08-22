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
			/// Добавляет Атрибут в Атрибуты.
			/// 
			/// Атрибут должен быть не равен null.
			/// Имя Атрибута должно быть не равно null.
			/// Имя Атрибута должно быть уникальным среди Атрибутов.
			/// </summary>
			public
			void
			Добавить(Атрибут Атрибут)
			{
				if (Атрибут == null)
				{
					throw
					new
					ArgumentNullException("Атрибут == null");
				}

				if (Атрибут.Имя == null)
				{
					throw
					new
					ArgumentNullException("Атрибут.Имя == null");
				}

				if (Содержат(Атрибут.Имя) == true)
				{
					throw
					new
					ArgumentException($"Атрибуты уже содержат Атрибут с именем \"{Атрибут.Имя}\"");
				}




				Атрибуты.Add(Атрибут);
			}
		}
	}
}
