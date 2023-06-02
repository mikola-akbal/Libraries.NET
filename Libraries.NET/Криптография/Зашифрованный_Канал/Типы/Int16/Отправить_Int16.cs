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
		/// Отправляет Int16 через Зашифрованный Канал
		/// </summary>
		/// 
		/// <param name="Int16">Int16, который нужно отправить</param>
		public async Task Отправить_Int16_Async(Int16 Int16)
		{
			// Создаём буфер для Int16
			byte[] Буфер = new byte[sizeof(Int16)];

			// Копируем в буфер Int16
			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					*(Int16 *)Указатель_На_Буфер = Int16;
				}
			}

			// Отправляем
			await Отправить_Async(Буфер);
		}
	}
}
