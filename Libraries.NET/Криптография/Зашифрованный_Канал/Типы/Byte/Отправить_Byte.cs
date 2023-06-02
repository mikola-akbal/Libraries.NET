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
		/// Отправляет Byte через Зашифрованный Канал
		/// </summary>
		/// 
		/// <param name="Byte">Byte, который нужно отправить</param>
		public async Task Отправить_Byte_Async(Byte Byte)
		{
			byte[] Буфер = new byte[sizeof(Byte)];

			Буфер[0] = Byte;

			await Отправить_Async(Буфер);
		}
	}
}
