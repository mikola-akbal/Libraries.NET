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
		/// Отправляет Guid? через Зашифрованный Канал
		/// </summary>
		/// 
		/// <param name="Guid_Null">Guid?, который нужно отправить</param>
		public async Task Отправить_Guid_Null_Async(Guid? Guid_Null)
		{
			// Отправляемый пакет - пустой или содержащий Guid
			byte[] Пакет;

			if (Guid_Null != null)
			{
				Пакет = ((Guid)Guid_Null).ToByteArray();
			}
			// Guid_Null == null
			else
			{
				// Отправляем пустой пакет - байтовый массив нулевой длины
				Пакет = Пустой_Пакет;
			}

			await Отправить_Async(Пакет);
		}
	}
}
