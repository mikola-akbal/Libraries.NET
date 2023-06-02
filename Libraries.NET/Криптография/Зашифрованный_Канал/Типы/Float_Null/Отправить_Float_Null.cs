using System.Threading.Tasks;




namespace Криптография
{
	public
	partial
	class
	Зашифрованный_Канал
	{
		/// <summary>
		/// Отправляет Float? через Зашифрованный Канал
		/// </summary>
		/// 
		/// <remarks>
		/// Имей в виду, что переданное по сети число может оказаться НЕЧИСЛОМ - NaN,
		/// по отношению к которому операторы сравнения не определены
		/// </remarks>
		/// 
		/// <param name="Float_Null">Float?, который нужно отправить</param>
		public async Task Отправить_Float_Null_Async(float? Float_Null)
		{
			// Отправляемый Пакет - пустой или содержащий Float
			byte[] Пакет;




			if (Float_Null != null)
			{
				// Создаём Пакет для Float
				Пакет = new byte[sizeof(float)];

				// Копируем в Пакет Float
				unsafe
				{
					fixed (byte * Указатель_На_Пакет = Пакет)
					{
						*(float *)Указатель_На_Пакет = (float)Float_Null;
					}
				}
			}

			// Float_Null == null
			else
			{
				// Отправляем пустой пакет - байтовый массив нулевой длины
				Пакет = Пустой_Пакет;
			}




			await Отправить_Async(Пакет);
		}
	}
}
