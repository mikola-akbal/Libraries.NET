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
		/// Копирует одну область памяти в другую
		/// </summary>
		/// 
		/// <param name="Назначение">Адрес памяти, куда будет произведено копирование</param>
		/// <param name="Источник">Адрес памяти, откуда будет произведено копирование</param>
		/// <param name="Длина">Длина в байтах</param>
		public
		static
		void
		Копировать
		(
			byte * Назначение,
			byte * Источник,
			int Длина
		)
		{
			if (Назначение == null)
			{
				throw
				new
				ArgumentNullException("Назначение == null");
			}

			if (Источник == null)
			{
				throw
				new
				ArgumentNullException("Источник == null");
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
				(UInt64 *)Назначение;

				UInt64 *
				Второй_Указатель_На_UInt64 =
				(UInt64 *)Источник;




				for (int Индекс_UInt64 = 0; Индекс_UInt64 < Количество_UInt64; Индекс_UInt64++)
				{
					*Первый_Указатель_На_UInt64 = *Второй_Указатель_На_UInt64;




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
				Назначение + Количество_UInt64 * sizeof(UInt64);

				byte *
				Второй_Указатель_На_Byte =
				Источник + Количество_UInt64 * sizeof(UInt64);




				for (int Индекс_Байта = 0; Индекс_Байта < Количество_Байт_В_Остатке; Индекс_Байта++)
				{
					*Первый_Указатель_На_Byte = *Второй_Указатель_На_Byte;




					Первый_Указатель_На_Byte++;

					Второй_Указатель_На_Byte++;
				}
			}
		}
	}
}
