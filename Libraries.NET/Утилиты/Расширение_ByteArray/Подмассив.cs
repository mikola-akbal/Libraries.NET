namespace Утилиты
{
	public
	static
	partial
	class
	Расширение_ByteArray
	{
		/// <summary>
		/// Возвращает подмассив
		/// </summary>
		/// 
		/// <param name="Смещение">Смещение, с которого начинается подмассив</param>
		/// <param name="Длина">Длина подмассива в байтах</param>
		public
		static
		byte[]
		Подмассив
		(
			this byte[] Массив,
			int Смещение,
			int Длина
		)
		{
			return
			Массив_Байтов.Подмассив
			(
				Массив:		Массив,
				Смещение:	Смещение,
				Длина:		Длина
			);
		}
	}
}
