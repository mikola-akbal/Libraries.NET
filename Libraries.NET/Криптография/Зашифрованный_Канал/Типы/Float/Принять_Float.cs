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
		/// Принимает Float через Зашифрованный Канал.
		/// Возвращает принятый Float.
		/// </summary>
		/// 
		/// <remarks>
		/// Имей в виду, что переданное по сети число может оказаться НЕЧИСЛОМ - NaN,
		/// по отношению к которому операторы сравнения не определены
		/// </remarks>
		/// 
		/// <param name="Таймаут">
		/// Таймаут в миллисекундах, после которого сокетная операция ReceiveAsync() выбрасывает исключение SocketException -
		/// в случае, если за указанное время данные не были получены.
		/// Может быть Timeout.Infinite.
		/// </param>
		public async Task<float> Принять_Float_Async(int Таймаут)
		{
			byte[] Буфер = new byte[sizeof(float)];

			int Длина = await Принять_Async(Буфер, Таймаут);

			// Если длина принятых данных не равна длине Float - это ошибка коммуникации
			if (Длина != sizeof(float))
			{
				throw new ArgumentOutOfRangeException($"При приёме Float вместо {sizeof(float)} байт получено {Длина} байт");
			}




			float Результат;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Результат = *(float *)Указатель_На_Буфер;
				}
			}

			return Результат;
		}
	}
}
