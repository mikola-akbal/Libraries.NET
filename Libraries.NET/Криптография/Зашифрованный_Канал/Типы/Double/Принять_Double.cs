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
		/// Принимает Double через Зашифрованный Канал.
		/// Возвращает принятый Double.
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
		public async Task<Double> Принять_Double_Async(int Таймаут)
		{
			byte[] Буфер = new byte[sizeof(Double)];

			int Длина = await Принять_Async(Буфер, Таймаут);

			// Если длина принятых данных не равна длине Double - это ошибка коммуникации
			if (Длина != sizeof(Double))
			{
				throw new ArgumentOutOfRangeException($"При приёме Double вместо {sizeof(Double)} байт получено {Длина} байт");
			}




			Double Результат;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Результат = *(Double *)Указатель_На_Буфер;
				}
			}

			return Результат;
		}
	}
}
