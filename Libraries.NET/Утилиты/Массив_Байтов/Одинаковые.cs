using System;




namespace Утилиты
{
	public
	static
	partial
	class
	Массив_Байтов
	{
		/// <summary>
		/// Возвращает bool - одинаковы ли два массива байтов
		/// </summary>
		/// 
		/// <remarks>
		/// Два массива одинаковы, если имеют одинаковую длину и одинаковое содержание всех байтов
		/// </remarks>
		public
		static
		bool
		Одинаковые
		(
			byte[] Первый,
			byte[] Второй
		)
		{
			if (Первый == null)
			{
				throw
				new
				ArgumentNullException("Первый == null");
			}

			if (Второй == null)
			{
				throw
				new
				ArgumentNullException("Второй == null");
			}




			if (Первый.Length != Второй.Length)
			{
				return
				false;
			}




			/// <summary>
			/// Равная длина массивов
			/// </summary>
			int
			Длина =
			Первый.Length;




			if (Длина == 0)
			{
				return
				true;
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
