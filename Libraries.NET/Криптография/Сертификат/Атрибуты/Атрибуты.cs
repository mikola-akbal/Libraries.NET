namespace Криптография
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
		Атрибуты
		{
			/// <summary>
			/// атрибуты
			/// </summary>
			/// 
			/// <remarks>
			/// Всегда не равны null
			/// </remarks>
			private
			readonly
			List<Атрибут>
			атрибуты;




			public
			Атрибуты()
			{
				атрибуты =
				new List<Атрибут>();
			}




			public
			Атрибуты(int Начальная_Ёмкость)
			{
				атрибуты =
				new List<Атрибут>(capacity: Начальная_Ёмкость);
			}
		}
	}
}
