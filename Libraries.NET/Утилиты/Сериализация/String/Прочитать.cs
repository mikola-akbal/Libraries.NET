using System.Text;




namespace Утилиты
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
		String
		{
			/// <summary>
			/// Десериализует String.
			/// Передвигает Смещение на количество прочитанных байт.
			/// </summary>
			/// 
			/// <remarks>
			/// Bool, показывающий, что String не равна null.
			/// 
			/// Если String не равна null:
			/// 
			/// Int32, больший или равный нулю, с длиной String в байтах.
			/// Длина должна быть чётной.
			/// 
			/// Байты String в формате UTF-16 LE.
			/// </remarks>
			public
			static
			string
			Прочитать
			(
				byte[] Массив_Байтов,
				ref System.Int32 Смещение
			)
			{
				bool
				Строка_Не_Равна_Null =
				Сериализация.Bool.Прочитать
				(
					Массив_Байтов,
					ref Смещение
				);




				if (Строка_Не_Равна_Null == false)
				{
					return
					null;
				}




				// Строка_Не_Равна_Null == true




				System.Int32
				Длина_Строки_В_Байтах =
				Сериализация.Int32_Больший_Или_Равный_Нулю.Прочитать
				(
					Массив_Байтов,
					ref Смещение
				);




				// Строка нулевой длины

				if (Длина_Строки_В_Байтах == 0)
				{
					return
					System.String.Empty;
				}




				// Длина должна быть чётной - на всякий случай

				if (Длина_Строки_В_Байтах % 2 != 0)
				{
					throw
					new
					Exception($"Длина_Строки_В_Байтах ({Длина_Строки_В_Байтах}) % 2 != 0");
				}




				string
				Строка =
				Encoding.Unicode.GetString
				(
					bytes:		Массив_Байтов,
					index:		Смещение,
					count:		Длина_Строки_В_Байтах
				);




				Смещение +=
				Длина_Строки_В_Байтах;




				return
				Строка;
			}
		}
	}
}
