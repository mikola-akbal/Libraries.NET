using System;
using System.Threading.Tasks;




namespace Криптография
{
	public
	partial
	class
	Зашифрованный_Канал
	{
		/// <summary>
		/// Принимает Guid через Зашифрованный Канал.
		/// Возвращает принятый Guid.
		/// </summary>
		public
		async
		Task<Guid>
		Принять_Guid_Async()
		{
			// Создаём буфер для Guid - 16-байтовый массив
			byte[] Буфер = new byte[16];

			// Принимаем данные
			int Длина = await Принять_Async(Буфер);

			// Если длина принятых данных не равна 16 байтам - это ошибка коммуникации
			if (Длина != 16)
			{
				// Выбрасываем исключение
				throw new ArgumentOutOfRangeException($"При приёме Guid вместо 16 байт получено {Длина} байт");
			}

			// Создаём Guid
			Guid Guid = new Guid(Буфер);

			// Возвращаем Guid
			return Guid;
		}
	}
}
