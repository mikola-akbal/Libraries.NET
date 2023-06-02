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
		/// Отправляет Double? через Зашифрованный Канал
		/// </summary>
		/// 
		/// <remarks>
		/// Имей в виду, что переданное по сети число может оказаться НЕЧИСЛОМ - NaN,
		/// по отношению к которому операторы сравнения не определены
		/// </remarks>
		/// 
		/// <param name="Double_Null">Double?, который нужно отправить</param>
		public async Task Отправить_Double_Null_Async(Double? Double_Null)
		{
			// Отправляемый Пакет - пустой или содержащий Double
			byte[] Пакет;




			if (Double_Null != null)
			{
				// Создаём Пакет для Double
				Пакет = new byte[sizeof(Double)];

				// Копируем в Пакет Double
				unsafe
				{
					fixed (byte * Указатель_На_Пакет = Пакет)
					{
						*(Double *)Указатель_На_Пакет = (Double)Double_Null;
					}
				}
			}

			// Double_Null == null
			else
			{
				// Отправляем пустой пакет - байтовый массив нулевой длины
				Пакет = Пустой_Пакет;
			}




			await Отправить_Async(Пакет);
		}
	}
}
