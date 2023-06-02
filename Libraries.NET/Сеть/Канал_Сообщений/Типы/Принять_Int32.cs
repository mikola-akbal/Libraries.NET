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
		/// Принимает Int32 через Канал Сообщений.
		/// Возвращает принятый Int32.
		/// </summary>
		/// 
		/// <param name="Таймаут">
		/// Таймаут в миллисекундах, после которого сокетная операция ReceiveAsync() выбрасывает исключение SocketException -
		/// в случае, если за указанное время данные не были получены.
		/// Может быть Timeout.Infinite.
		/// </param>
		public async Task<Int32> Принять_Int32_Async(int Таймаут)
		{
			// Создаём буфер для Int32
			byte[] Буфер = new byte[sizeof(Int32)];

			// Принимаем данные
			int Length = await Принять_Async(Буфер, Таймаут);

			// Если длина принятых данных не равна длине Int32 - это ошибка коммуникации
			if (Length != sizeof(Int32))
			{
				// Выбрасываем исключение
				throw new ArgumentOutOfRangeException($"При приёме Int32 вместо {sizeof(Int32)} байт получено {Length} байт");
			}

			// Копируем Int32
			Int32 Result;
			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Result = *(Int32 *)Указатель_На_Буфер;
				}
			}

			// Возвращаем результат
			return Result;
		}
	}
}
