namespace Криптография
{
	public
	partial
	class
	Сертификат
	{
		private
		static
		partial
		class
		Сериализация
		{
			private
			static
			partial
			class
			Атрибут
			{
				/// <summary>
				/// Тип Атрибута
				/// </summary>
				/// 
				/// <remarks>
				/// Числовые константы изменять нельзя, потому что они вписываются в Сертификаты
				/// </remarks>
				private
				enum
				Тип : Int32
				{
					/// <summary>
					/// Значением Атрибута является null
					/// </summary>
					Null = 0,




					/// <summary>
					/// Значением Атрибута является bool
					/// </summary>
					Bool = 1,




					/// <summary>
					/// Значением Атрибута является byte
					/// </summary>
					Byte = 2,




					/// <summary>
					/// Значением Атрибута является sbyte
					/// </summary>
					SByte = 3,




					/// <summary>
					/// Значением Атрибута является Int16
					/// </summary>
					Int16 = 4,




					/// <summary>
					/// Значением Атрибута является UInt16
					/// </summary>
					UInt16 = 5,




					/// <summary>
					/// Значением Атрибута является Int32
					/// </summary>
					Int32 = 7,




					/// <summary>
					/// Значением Атрибута является UInt32
					/// </summary>
					UInt32 = 8,




					/// <summary>
					/// Значением Атрибута является Int64
					/// </summary>
					Int64 = 9,




					/// <summary>
					/// Значением Атрибута является UInt64
					/// </summary>
					UInt64 = 10,




					/// <summary>
					/// Значением Атрибута является Single
					/// </summary>
					Single = 11,




					/// <summary>
					/// Значением Атрибута является Double
					/// </summary>
					Double = 12,




					/// <summary>
					/// Значением Атрибута является Guid
					/// </summary>
					Guid = 14,




					/// <summary>
					/// Значением Атрибута является DateTime
					/// </summary>
					DateTime = 15,




					/// <summary>
					/// Значением Атрибута является String
					/// </summary>
					String = 16,




					/// <summary>
					/// Значением Атрибута является byte[]
					/// </summary>
					Массив_Байтов = 17,
				}
			}
		}
	}
}
