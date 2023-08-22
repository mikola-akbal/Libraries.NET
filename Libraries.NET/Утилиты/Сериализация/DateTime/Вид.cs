namespace
Утилиты
{
	public
	static
	partial
	class
	Сериализация
	{
		public
		static
		partial
		class
		DateTime
		{
			/// <summary>
			/// Вид времени
			/// </summary>
			/// 
			/// <remarks>
			/// Изменять числовые значения констант нельзя,
			/// потому что они могут быть вписаны в Сертификаты
			/// </remarks>
			private
			enum
			Вид : Byte
			{
				Unspecified = 0,

				Utc = 1,

				Local = 2,
			}
		}
	}
}
