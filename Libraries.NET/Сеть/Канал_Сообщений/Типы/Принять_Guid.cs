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
		/// Принимает Guid через Канал Сообщений.
		/// Возвращает принятый Guid.
		/// </summary>
		/// 
		/// <param name="Таймаут">
		/// Таймаут в миллисекундах, после которого сокетная операция ReceiveAsync() выбрасывает исключение SocketException -
		/// в случае, если за указанное время данные не были получены.
		/// Может быть Timeout.Infinite.
		/// </param>
		public async Task<Guid> Принять_Guid_Async(int Таймаут)
		{
			// Создаём буфер для Guid - 16-байтовый массив
			byte[] Буфер = new byte[16];

			// Принимаем данные
			int Length = await Принять_Async(Буфер, Таймаут);

			// Если длина принятых данных не равна 16 байтам - это ошибка коммуникации
			if (Length != 16)
			{
				// Выбрасываем исключение
				throw new ArgumentOutOfRangeException($"При приёме Guid вместо 16 байт получено {Length} байт");
			}

			// Создаём Guid
			Guid Guid = new Guid(Буфер);

			// Возвращаем Guid
			return Guid;
		}
	}
}
