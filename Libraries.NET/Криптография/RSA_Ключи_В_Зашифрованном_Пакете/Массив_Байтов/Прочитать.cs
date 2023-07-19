using Утилиты;




namespace Криптография
{
	public
	static
	partial
	class
	RSA_Ключи_В_Зашифрованном_Пакете
	{
		private
		static
		partial
		class
		Массив_Байтов
		{
			/// <summary>
			/// Читает и возвращает Массив Байтов из массива байтов
			/// </summary>
			/// 
			/// <remarks>
			/// 1) bool, показывающий, что массив не равен null.
			/// 
			/// Если массив не равен null:
			/// 
			/// 2) Int32 с длиной массива.
			/// 
			/// 3) Байты массива.
			/// </remarks>
			public
			static
			byte[]
			Прочитать
			(
				byte[] Массив_Байтов,
				ref Int32 Смещение
			)
			{
				if (Массив_Байтов == null)
				{
					throw
					new
					ArgumentNullException("Массив_Байтов == null");
				}




				byte
				Массив_Не_Равен_Null =
				Массив_Байтов[Смещение];

				Смещение += sizeof(byte);




				if (Массив_Не_Равен_Null == 1)
				{
					Int32
					Длина =
					BitConverter.ToInt32
					(
						value:			Массив_Байтов,
						startIndex:		Смещение
					);

					Смещение += sizeof(Int32);




					if (Длина < 0)
					{
						throw
						new
						Exception($"Длина ({Длина}) < 0");
					}




					if (Длина == 0)
					{
						return
						new byte[0];
					}




					byte[]
					Массив =
					Массив_Байтов.Подмассив
					(
						Смещение:	Смещение,
						Длина:		Длина
					);

					Смещение += Длина;




					return
					Массив;
				}
				else if (Массив_Не_Равен_Null == 0)
				{
					return
					null;
				}
				else
				{
					throw
					new
					Exception($"Неизвестное значение Массив_Не_Равен_Null. Массив_Не_Равен_Null = {Массив_Не_Равен_Null}.");
				}
			}
		}
	}
}
