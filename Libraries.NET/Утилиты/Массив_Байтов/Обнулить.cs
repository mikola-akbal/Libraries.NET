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
		/// Заполняет указанную область Массива нулями
		/// </summary>
		/// 
		/// <param name="Смещение">Смещение, с которого начинается область для заполнения нулями</param>
		/// <param name="Длина">Длина области для заполнения в байтах</param>
		public
		static
		void
		Обнулить
		(
			byte[] Массив,
			int Смещение,
			int Длина
		)
		{
			Заполнить(Массив, Смещение, Длина, Значение: 0x00);
		}




		/// <summary>
		/// Заполняет Массив нулями
		/// </summary>
		public
		static
		void
		Обнулить(byte[] Массив)
		{
			if (Массив == null)
			{
				throw new ArgumentNullException($"Массив == null");
			}




			// Обнулять нечего - обнуление окончено
			if (Массив.Length == 0)
			{
				return;
			}




			Обнулить(Массив, Смещение: 0, Длина: Массив.Length);
		}
	}
}
