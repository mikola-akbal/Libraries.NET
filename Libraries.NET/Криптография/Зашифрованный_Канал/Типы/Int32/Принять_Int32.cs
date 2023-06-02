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
		/// Принимает Int32 через Зашифрованный Канал.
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
			byte[] Буфер = new byte[sizeof(Int32)];

			int Длина = await Принять_Async(Буфер, Таймаут);

			// Если длина принятых данных не равна длине Int32 - это ошибка коммуникации
			if (Длина != sizeof(Int32))
			{
				throw new ArgumentOutOfRangeException($"При приёме Int32 вместо {sizeof(Int32)} байт получено {Длина} байт");
			}




			Int32 Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(Int32 *)Указатель_На_Буфер;
				}
			}




			return Число;
		}
	}
}
