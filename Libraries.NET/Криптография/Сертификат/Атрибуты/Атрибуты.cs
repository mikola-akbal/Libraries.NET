namespace
Криптография
{
	public
	partial
	class
	Сертификат
	{
		/// <summary>
		/// Атрибуты Сертификата
		/// </summary>
		public
		partial
		class
		Атрибуты_
		{
			/// <summary>
			/// Атрибуты
			/// </summary>
			/// 
			/// <remarks>
			/// Всегда не равны null
			/// </remarks>
			private
			readonly
			List<Атрибут>
			Атрибуты;




			public
			Атрибуты_()
			{
				Атрибуты =
				new
				List<Атрибут>();
			}




			public
			Атрибуты_(int Начальная_Ёмкость)
			{
				Атрибуты =
				new
				List<Атрибут>(capacity: Начальная_Ёмкость);
			}
		}
	}
}
