using System.Threading.Tasks;




namespace Криптография
{
	public
	partial
	class
	Зашифрованный_Канал
	{
		/// <summary>
		/// Отправляет Float через Зашифрованный Канал
		/// </summary>
		/// 
		/// <remarks>
		/// Имей в виду, что переданное по сети число может оказаться НЕЧИСЛОМ - NaN,
		/// по отношению к которому операторы сравнения не определены
		/// </remarks>
		/// 
		/// <param name="Float">Float, который нужно отправить</param>
		public async Task Отправить_Float_Async(float Float)
		{
			byte[] Буфер = new byte[sizeof(float)];

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					*(float *)Указатель_На_Буфер = Float;
				}
			}

			await Отправить_Async(Буфер);
		}
	}
}
