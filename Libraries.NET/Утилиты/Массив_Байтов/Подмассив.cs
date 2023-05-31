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
			byte[] Массив,
			int Смещение,
			int Длина
		)
		{
			if (Массив == null)
			{
				throw new ArgumentNullException($"Массив == null");
			}

			if (Смещение + Длина > Массив.Length)
			{
				throw new ArgumentException($"Смещение ({Смещение}) + Длина ({Длина}) > Массив.Length ({Массив.Length})");
			}




			byte[] Подмассив = new byte[Длина];

			unsafe
			{
				fixed (byte * Указатель_На_Массив = Массив,
							  Указатель_На_Подмассив = Подмассив)
				{
					Память.Копировать(Указатель_На_Подмассив, Указатель_На_Массив + Смещение, Длина);
				}
			}




			return Подмассив;
		}
	}
}
