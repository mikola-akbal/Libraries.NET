using System;
using System.Text;
using System.Threading.Tasks;




namespace Криптография
{
	public
	partial
	class
	Зашифрованный_Канал
	{
		/// <summary>
		/// Принимает строку (не равную null) через Зашифрованный Канал.
		/// Возвращает принятую строку.
		/// </summary>
		/// 
		/// <param name="Максимальная_Длина">Максимальная длина строки в знаках Char (String.Length)</param>
		public
		async
		Task<String>
		Принять_String_Async(int Максимальная_Длина)
		{
			// Несуррогатный Char (диапазоны значений 0x0000 - 0xD7FF и 0xE000 - 0xFFFF, прямо отображаемые на значения Unicode),
			// в худшем случае, кодируется тремя байтами UTF-8.
			// 
			// Суррогатная пара из двух Char, имеющая общую длину 4 байта, и кодирующая диапазон значений Unicode 0x10000 - 0x10FFFF,
			// в UTF-8 кодируется тоже 4 байтами.
			// 
			// Получается, в худшем случае нам нужно 3 байта UTF-8 для каждого символа Char.

			// Создаём буфер для приёма байтов UTF-8
			byte[] Буфер = new byte[3 * Максимальная_Длина];

			int Длина = await Принять_Async(Буфер);

			// Декодируем UTF-8 в строку C# (UTF-16)
			string Строка = Encoding.UTF8.GetString(Буфер, 0, Длина);

			if (Строка.Length > Максимальная_Длина)
			{
				throw new ArgumentOutOfRangeException("Принята Строка длинней максимальной длины");
			}

			return Строка;
		}
	}
}
