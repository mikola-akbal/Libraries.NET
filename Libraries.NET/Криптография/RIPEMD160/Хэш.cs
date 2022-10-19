using System;
using System.Text;

namespace Криптография
{
	public partial class RIPEMD160
	{
		/// <summary>
		/// Вычисляет и возвращает 20-байтовый хэш RIPEMD160
		/// </summary>
		/// 
		/// <param name="Буфер">Буфер, хэш которого нужно вычислить</param>
		public byte[] Хэш(byte[] Буфер)
		{
			var RIPEMD160 = Выдать_RIPEMD160();

			byte[] Хэш = RIPEMD160.ComputeHash(Буфер);

			Пул.Вернуть(RIPEMD160);

			return Хэш;
		}




		/// <summary>
		/// Вычисляет и возвращает 20-байтовый хэш RIPEMD160
		/// </summary>
		/// 
		/// <param name="Буфер">Буфер, содержащий область, хэш которой нужно вычислить</param>
		/// <param name="Смещение">Смещение в Буфере, с которого начинаецца область</param>
		/// <param name="Длина">Длина области в байтах</param>
		public byte[] Хэш(byte[] Буфер, int Смещение, int Длина)
		{
			var RIPEMD160 = Выдать_RIPEMD160();

			byte[] Хэш = RIPEMD160.ComputeHash(Буфер, Смещение, Длина);

			Пул.Вернуть(RIPEMD160);

			return Хэш;
		}




		/// <summary>
		/// Вычисляет и возвращает 20-байтовый хэш RIPEMD160 Строки
		/// </summary>
		/// 
		/// <param name="Строка">Строка, хэш которой нужно вычислить</param>
		/// 
		/// <remarks>
		/// Строка преобразуецца в массив байтов в кодировке Unicode (UTF-16 LE),
		/// и вычисляецца хэш RIPEMD160 этого массива
		/// </remarks>
		public byte[] Хэш(string Строка)
		{
			// Кодировку не изменяй, потому что поменяюцца хэши
			// Если поменяешь - станет невозможно использовать уже сохранённые
			// 
			// Преобразование в Unicode должно происходить быстрее, чем в UTF8,
			// потому что C# именно в этом формате строки и хранит
			byte[] Байты = Encoding.Unicode.GetBytes(Строка);

			var RIPEMD160 = Выдать_RIPEMD160();

			byte[] Хэш = RIPEMD160.ComputeHash(Байты);

			Пул.Вернуть(RIPEMD160);

			return Хэш;
		}
	}
}
