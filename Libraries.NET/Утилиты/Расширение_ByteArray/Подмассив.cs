namespace Утилиты
{
	public
	static
	partial
	class
	Расширение_ByteArray
	{
		/// <summary>
		/// Возвращает Подмассив
		/// </summary>
		/// 
		/// <param name="Смещение">Смещение, с которого начинается Подмассив</param>
		/// <param name="Длина">Длина Подмассива в байтах</param>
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
			return Массив_Байтов.Подмассив(Массив, Смещение, Длина);
		}
	}
}
