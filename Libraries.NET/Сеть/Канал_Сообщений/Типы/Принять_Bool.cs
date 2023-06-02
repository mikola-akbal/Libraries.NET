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
		/// Принимает Bool через Канал Сообщений.
		/// Возвращает принятый Bool.
		/// </summary>
		/// 
		/// <param name="Таймаут">
		/// Таймаут в миллисекундах, после которого сокетная операция ReceiveAsync() выбрасывает исключение SocketException -
		/// в случае, если за указанное время данные не были получены.
		/// Может быть Timeout.Infinite.
		/// </param>
		public async Task<bool> Принять_Bool_Async(int Таймаут)
		{
			// Создаём буфер для Bool
			byte[] Буфер = new byte[1];

			// Принимаем данные
			int Length = await Принять_Async(Буфер, Таймаут);

			// Если длина принятых данных не равна 1 байту - это ошибка коммуникации
			if (Length != 1)
			{
				// Выбрасываем исключение
				throw new ArgumentOutOfRangeException($"При приёме Bool вместо 1 байта получено {Length} байт");
			}

			// Единица означает true
			if (Буфер[0] == 1)
			{
				return true;
			}
			// Ноль означает false
			else if (Буфер[0] == 0)
			{
				return false;
			}
			// Другие значения - ошибка
			else
			{
				// Выбрасываем исключение
				throw new ArgumentOutOfRangeException($"При приёме Bool получено неизвестное численное значение ({Буфер[0]})");
			}
		}
	}
}
