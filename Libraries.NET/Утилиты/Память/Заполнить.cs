using System;




namespace Утилиты
{
	unsafe
	public
	static
	partial
	class
	Память
	{
		/// <summary>
		/// Заполняет область памяти указанным значением
		/// </summary>
		/// 
		/// <param name="Адрес">Адрес памяти, с которого начинается область для заполнения</param>
		/// <param name="Длина">Длина области для заполнения в байтах</param>
		/// <param name="Значение">Значение, которое будет помещено в каждый байт заполняемой области</param>
		public
		static
		void
		Заполнить
		(
			byte * Адрес,
			int Длина,
			byte Значение
		)
		{
			if (Адрес == null)
			{
				throw
				new
				ArgumentNullException("Адрес == null");
			}

			if (Длина < 0)
			{
				throw
				new
				ArgumentOutOfRangeException($"Длина ({Длина}) < 0");
			}




			/// <summary>
			/// Количество целых UInt64 в Длине
			/// </summary>
			int
			Количество_UInt64 =
			Длина / sizeof(UInt64);




			if (Количество_UInt64 > 0)
			{
				UInt16
				Значение_UInt16 =
				(UInt16)Значение;

				Значение_UInt16 <<= 8;

				Значение_UInt16 |= (UInt16)Значение;




				UInt32
				Значение_UInt32 =
				(UInt32)Значение_UInt16;

				Значение_UInt32 <<= 16;

				Значение_UInt32 |= (UInt32)Значение_UInt16;




				UInt64
				Значение_UInt64 =
				(UInt64)Значение_UInt32;

				Значение_UInt64 <<= 32;

				Значение_UInt64 |= (UInt64)Значение_UInt32;




				UInt64 *
				Указатель_На_UInt64 =
				(UInt64 *)Адрес;




				for (int Индекс_UInt64 = 0; Индекс_UInt64 < Количество_UInt64; Индекс_UInt64++)
				{
					*Указатель_На_UInt64 = Значение_UInt64;




					Указатель_На_UInt64++;
				}
			}




			int
			Количество_Байт_В_Остатке =
			Длина % sizeof(UInt64);




			if (Количество_Байт_В_Остатке > 0)
			{
				byte *
				Указатель_На_Byte =
				Адрес + Количество_UInt64 * sizeof(UInt64);




				for (int Индекс_Байта = 0; Индекс_Байта < Количество_Байт_В_Остатке; Индекс_Байта++)
				{
					*Указатель_На_Byte = Значение;




					Указатель_На_Byte++;
				}
			}
		}
	}
}
