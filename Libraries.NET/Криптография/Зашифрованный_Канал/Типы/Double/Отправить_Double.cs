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
		/// Отправляет Double через Зашифрованный Канал
		/// </summary>
		/// 
		/// <remarks>
		/// Имей в виду, что переданное по сети число может оказаться НЕЧИСЛОМ - NaN,
		/// по отношению к которому операторы сравнения не определены
		/// </remarks>
		/// 
		/// <param name="Double">Double, который нужно отправить</param>
		public async Task Отправить_Double_Async(Double Double)
		{
			byte[] Буфер = new byte[sizeof(Double)];

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					*(Double *)Указатель_На_Буфер = Double;
				}
			}

			await Отправить_Async(Буфер);
		}
	}
}
