namespace
Криптография
{
	public
	partial
	class
	Сертификат
	{
		/// <summary>
		/// Атрибут Сертификата
		/// </summary>
		public
		partial
		class
		Атрибут
		{
			/// <summary>
			/// Имя Атрибута
			/// </summary>
			/// 
			/// <remarks>
			/// Всегда не равно null
			/// </remarks>
			public
			string
			Имя
			{ get; set; } =
			String.Empty;




			/// <summary>
			/// Значение Атрибута
			/// </summary>
			/// 
			/// <remarks>
			/// Может быть равно null
			/// </remarks>
			public
			object
			Значение
			{ get; set; } =
			null;
		}
	}
}
