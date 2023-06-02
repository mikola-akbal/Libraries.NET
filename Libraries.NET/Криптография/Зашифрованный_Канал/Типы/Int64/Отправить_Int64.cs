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
		/// Отправляет Int64 через Зашифрованный Канал
		/// </summary>
		/// 
		/// <param name="Int64">Int64, который нужно отправить</param>
		public async Task Отправить_Int64_Async(Int64 Int64)
		{
			// Создаём буфер для Int64
			byte[] Буфер = new byte[sizeof(Int64)];

			// Копируем в буфер Int64
			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					*(Int64 *)Указатель_На_Буфер = Int64;
				}
			}

			// Отправляем
			await Отправить_Async(Буфер);
		}
	}
}
