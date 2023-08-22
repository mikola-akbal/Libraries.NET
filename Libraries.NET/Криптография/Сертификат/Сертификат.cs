namespace
Криптография
{
	/// <summary>
	/// Сертификат
	/// </summary>
	/// 
	/// <remarks>
	/// Множество подписанных Атрибутов
	/// 
	/// TODO: пересмотреть сущность Сертификата.
	/// </remarks>
	public
	partial
	class
	Сертификат
	{
		/// <summary>
		/// Атрибуты
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равны null
		/// </remarks>
		public
		Атрибуты_
		Атрибуты
		{ get; set; } =
		new Атрибуты_(Начальная_Ёмкость: 0);




		/// <summary>
		/// Открытые Ключи
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равны null
		/// </remarks>
		public
		Открытые_Ключи_
		Открытые_Ключи
		{ get; set; } =
		new Открытые_Ключи_();




		/// <summary>
		/// Подпись
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равна null
		/// </remarks>
		public
		Подпись_
		Подпись
		{ get; set; } =
		new Подпись_();
	}
}
