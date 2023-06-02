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
		/// Отправляет Int32? через Зашифрованный Канал
		/// </summary>
		/// 
		/// <param name="Int32_Null">Int32?, который нужно отправить</param>
		public async Task Отправить_Int32_Null_Async(Int32? Int32_Null)
		{
			// Отправляемый Пакет - пустой или содержащий Int32
			byte[] Пакет;




			if (Int32_Null != null)
			{
				// Создаём Пакет для Int32
				Пакет = new byte[sizeof(Int32)];

				// Копируем в Пакет Int32
				unsafe
				{
					fixed (byte * Указатель_На_Пакет = Пакет)
					{
						*(Int32 *)Указатель_На_Пакет = (Int32)Int32_Null;
					}
				}
			}

			// Int32_Null == null
			else
			{
				// Отправляем пустой пакет - байтовый массив нулевой длины
				Пакет = Пустой_Пакет;
			}




			await Отправить_Async(Пакет);
		}
	}
}
