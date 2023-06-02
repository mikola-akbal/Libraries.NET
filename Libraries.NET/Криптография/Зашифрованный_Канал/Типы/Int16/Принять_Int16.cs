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
		/// Принимает Int16 через Зашифрованный Канал.
		/// Возвращает принятый Int16.
		/// </summary>
		/// 
		/// <param name="Таймаут">
		/// Таймаут в миллисекундах, после которого сокетная операция ReceiveAsync() выбрасывает исключение SocketException -
		/// в случае, если за указанное время данные не были получены.
		/// Может быть Timeout.Infinite.
		/// </param>
		public async Task<Int16> Принять_Int16_Async(int Таймаут)
		{
			byte[] Буфер = new byte[sizeof(Int16)];

			int Длина = await Принять_Async(Буфер, Таймаут);

			// Если длина принятых данных не равна длине Int16 - это ошибка коммуникации
			if (Длина != sizeof(Int16))
			{
				throw new ArgumentOutOfRangeException($"При приёме Int16 вместо {sizeof(Int16)} байт получено {Длина} байт");
			}




			Int16 Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(Int16 *)Указатель_На_Буфер;
				}
			}




			return Число;
		}
	}
}
