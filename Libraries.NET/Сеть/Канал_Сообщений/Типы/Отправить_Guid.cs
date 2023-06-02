using System;
using System.Threading.Tasks;

namespace Сеть
{
	public
	partial
	class
	Канал_Сообщений
	{
		/// <summary>
		/// Отправляет Guid через Канал Сообщений
		/// </summary>
		/// 
		/// <param name="Guid">Guid, который нужно отправить</param>
		public async Task Отправить_Guid_Async(Guid Guid)
		{
			// Берём байты Guid - 16-байтовый массив
			byte[] Bytes = Guid.ToByteArray();

			// Отправляем
			await Отправить_Async(Bytes);
		}
	}
}
