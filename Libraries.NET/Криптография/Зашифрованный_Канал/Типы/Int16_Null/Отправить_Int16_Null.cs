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
		/// Отправляет Int16? через Зашифрованный Канал
		/// </summary>
		/// 
		/// <param name="Int16_Null">Int16?, который нужно отправить</param>
		public async Task Отправить_Int16_Null_Async(Int16? Int16_Null)
		{
			// Отправляемый Пакет - пустой или содержащий Int16
			byte[] Пакет;




			if (Int16_Null != null)
			{
				// Создаём Пакет для Int16
				Пакет = new byte[sizeof(Int16)];

				// Копируем в Пакет Int16
				unsafe
				{
					fixed (byte * Указатель_На_Пакет = Пакет)
					{
						*(Int16 *)Указатель_На_Пакет = (Int16)Int16_Null;
					}
				}
			}
			// Int16_Null == null
			else
			{
				// Отправляем пустой пакет - байтовый массив нулевой длины
				Пакет = Пустой_Пакет;
			}




			await Отправить_Async(Пакет);
		}
	}
}
