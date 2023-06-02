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
		/// Отправляет Int32 через Зашифрованный Канал
		/// </summary>
		/// 
		/// <param name="Int32">Int32, который нужно отправить</param>
		public async Task Отправить_Int32_Async(Int32 Int32)
		{
			// Создаём буфер для Int32
			byte[] Буфер = new byte[sizeof(Int32)];

			// Копируем в буфер Int32
			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					*(Int32 *)Указатель_На_Буфер = Int32;
				}
			}

			// Отправляем
			await Отправить_Async(Буфер);
		}
	}
}
