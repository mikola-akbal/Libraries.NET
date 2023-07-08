using System;
using Утилиты;




namespace Криптография
{
	public
	static
	partial
	class
	RIPEMD160
	{
		/// <summary>
		/// Возвращает bool - равны ли хэши RIPEMD160
		/// </summary>
		public
		static
		bool
		Хэши_Равны
		(
			byte[] Первый,
			byte[] Второй
		)
		{
			if (Первый == null)
			{
				throw
				new
				ArgumentNullException($"Первый == null");
			}

			if (Первый.Length != Длина)
			{
				throw
				new
				ArgumentOutOfRangeException($"Первый.Length ({Первый.Length}) != Длина ({Длина})");
			}

			if (Второй == null)
			{
				throw
				new
				ArgumentNullException($"Второй == null");
			}

			if (Второй.Length != Длина)
			{
				throw
				new
				ArgumentOutOfRangeException($"Второй.Length ({Второй.Length}) != Длина ({Длина})");
			}




			unsafe
			{
				fixed (byte * Указатель_На_Первый = Первый,
							  Указатель_На_Второй = Второй)
				{
					return
					Память.Одинаковая
					(
						Первая_Область:		Указатель_На_Первый,
						Вторая_Область:		Указатель_На_Второй,
						Длина:				Длина
					);
				}
			}
		}
	}
}
