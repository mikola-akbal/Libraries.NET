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
		/// Возвращает bool - одинаковы ли указанные области памяти
		/// </summary>
		/// 
		/// <param name="Первая_Область">Адрес первой области памяти</param>
		/// <param name="Вторая_Область">Адрес второй области памяти</param>
		/// <param name="Длина">Длина в байтах</param>
		public
		static
		bool
		Одинаковая
		(
			byte * Первая_Область,
			byte * Вторая_Область,
			int Длина
		)
		{
			if (Первая_Область == null)
			{
				throw
				new
				ArgumentNullException("Первая_Область == null");
			}

			if (Вторая_Область == null)
			{
				throw
				new
				ArgumentNullException("Вторая_Область == null");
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
				UInt64 *
				Первый_Указатель_На_UInt64 =
				(UInt64 *)Первая_Область;

				UInt64 *
				Второй_Указатель_На_UInt64 =
				(UInt64 *)Вторая_Область;




				for (int Индекс_UInt64 = 0; Индекс_UInt64 < Количество_UInt64; Индекс_UInt64++)
				{
					if (*Первый_Указатель_На_UInt64 != *Второй_Указатель_На_UInt64)
					{
						return
						false;
					}




					Первый_Указатель_На_UInt64++;

					Второй_Указатель_На_UInt64++;
				}
			}




			int
			Количество_Байт_В_Остатке =
			Длина % sizeof(UInt64);




			if (Количество_Байт_В_Остатке > 0)
			{
				byte *
				Первый_Указатель_На_Byte =
				Первая_Область + Количество_UInt64 * sizeof(UInt64);

				byte *
				Второй_Указатель_На_Byte =
				Вторая_Область + Количество_UInt64 * sizeof(UInt64);




				for (int Индекс_Байта = 0; Индекс_Байта < Количество_Байт_В_Остатке; Индекс_Байта++)
				{
					if (*Первый_Указатель_На_Byte != *Второй_Указатель_На_Byte)
					{
						return
						false;
					}




					Первый_Указатель_На_Byte++;

					Второй_Указатель_На_Byte++;
				}
			}




			return
			true;
		}
	}
}
