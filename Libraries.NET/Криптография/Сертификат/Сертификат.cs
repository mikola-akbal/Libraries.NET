namespace Криптография
{
	/// <summary>
	/// Сертификат
	/// </summary>
	/// 
	/// <remarks>
	/// Множество подписанных Атрибутов
	/// </remarks>
	public
	partial
	class
	Сертификат
	{
		/// <summary>
		/// Открытые Ключи
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равны null
		/// </remarks>
		public
		Открытые_Ключи
		Открытые_Ключи_
		{ get; set; } =
		new Открытые_Ключи();




		/// <summary>
		/// Атрибуты
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равны null
		/// </remarks>
		public
		Атрибуты
		Атрибуты_
		{ get; set; } =
		new Атрибуты(Начальная_Ёмкость: 0);




		/// <summary>
		/// Подпись
		/// </summary>
		/// 
		/// <remarks>
		/// Всегда не равна null
		/// </remarks>
		public
		byte[]
		Подпись
		{ get; set; } =
		new byte[0];
	}
}
