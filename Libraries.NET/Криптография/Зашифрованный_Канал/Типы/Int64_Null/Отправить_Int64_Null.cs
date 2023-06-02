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
		/// Отправляет Int64? через Зашифрованный Канал
		/// </summary>
		/// 
		/// <param name="Int64_Null">Int64?, который нужно отправить</param>
		public async Task Отправить_Int64_Null_Async(Int64? Int64_Null)
		{
			// Отправляемый Пакет - пустой или содержащий Int64
			byte[] Пакет;




			if (Int64_Null != null)
			{
				// Создаём Пакет для Int64
				Пакет = new byte[sizeof(Int64)];

				// Копируем в Пакет Int64
				unsafe
				{
					fixed (byte * Указатель_На_Пакет = Пакет)
					{
						*(Int64 *)Указатель_На_Пакет = (Int64)Int64_Null;
					}
				}
			}

			// Int64_Null == null
			else
			{
				// Отправляем пустой пакет - байтовый массив нулевой длины
				Пакет = Пустой_Пакет;
			}




			await Отправить_Async(Пакет);
		}
	}
}
