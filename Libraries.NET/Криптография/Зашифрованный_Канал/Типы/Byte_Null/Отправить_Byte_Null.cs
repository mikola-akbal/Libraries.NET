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
		/// Отправляет Byte? через Зашифрованный Канал
		/// </summary>
		/// 
		/// <param name="Byte_Null">Byte?, который нужно отправить</param>
		public async Task Отправить_Byte_Null_Async(Byte? Byte_Null)
		{
			// Отправляемый пакет - пустой или содержащий отправляемый байт
			byte[] Пакет;

			if (Byte_Null != null)
			{
				Пакет = new byte[sizeof(Byte)];

				// Кладём в него отправляемый байт
				Пакет[0] = (Byte)Byte_Null;
			}

			// Иначе - Byte_Null равен null
			else
			{
				// Отправляем пустой пакет - байтовый массив нулевой длины
				Пакет = Пустой_Пакет;
			}

			await Отправить_Async(Пакет);
		}
	}
}
