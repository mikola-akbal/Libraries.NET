namespace
Криптография
{
	public
	partial
	class
	Сертификат
	{
		/// <summary>
		/// Открытые Ключи
		/// </summary>
		public
		partial
		class
		Открытые_Ключи_
		{
			/// <summary>
			/// Exponent
			/// </summary>
			/// 
			/// <remarks>
			/// Всегда не равна null
			/// </remarks>
			public
			byte[]
			Exponent
			{ get; set; } =
			new
			byte[0];




			/// <summary>
			/// Modulus
			/// </summary>
			/// 
			/// <remarks>
			/// Всегда не равен null
			/// </remarks>
			public
			byte[]
			Modulus
			{ get; set; } =
			new
			byte[0];
		}
	}
}
