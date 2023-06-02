using System;
using System.Threading.Tasks;




namespace Сеть
{
	public
	partial
	class
	Канал_Сообщений
	{
		/// <summary>
		/// Принимает Guid через канал сообщений.
		/// Возвращает принятый Guid.
		/// </summary>
		public
		async
		Task<Guid>
		Принять_Guid_Async()
		{
			// Создаём буфер для Guid - 16-байтовый массив
			byte[] Буфер = new byte[16];

			int Длина = await Принять_Async(Буфер);

			// Если длина принятых данных не равна 16 байтам - это ошибка коммуникации
			if (Длина != 16)
			{
				throw new ArgumentOutOfRangeException($"При приёме Guid вместо 16 байт получено {Длина} байт");
			}

			// Создаём Guid
			Guid Guid = new Guid(Буфер);

			return Guid;
		}
	}
}
