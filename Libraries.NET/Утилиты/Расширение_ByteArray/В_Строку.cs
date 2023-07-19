namespace Утилиты
{
	/// <summary>
	/// Расширение массива байтов
	/// </summary>
	public
	static
	partial
	class
	Расширение_ByteArray
	{
		/// <summary>
		/// Возвращает массив байтов в виде строки
		/// </summary>
		/// 
		/// <param name="Регистр">Регистр шестнадцатеричных цифр: true - большие, false - маленькие</param>
		public
		static
		string
		В_Строку
		(
			this byte[] Массив,
			bool Точка_Между_Байтами = false,
			bool Регистр = false
		)
		{
			return
			Массив_Байтов.В_Строку
			(
				Массив:					Массив,
				Точка_Между_Байтами:	Точка_Между_Байтами,
				Регистр:				Регистр
			);
		}
	}
}
