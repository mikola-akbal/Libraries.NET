using System.Threading.Tasks;




namespace Криптография
{
	public
	partial
	class
	Зашифрованный_Канал
	{
		/// <summary>
		/// Отправляет bool? через Зашифрованный Канал
		/// </summary>
		/// 
		/// <param name="Bool_Null">bool?, который нужно отправить</param>
		public async Task Отправить_Bool_Null_Async(bool? Bool_Null)
		{
			// Отправляемый пакет - пустой или содержащий один байт
			byte[] Буфер;

			if (Bool_Null != null)
			{
				Буфер = new byte[1];

				// Пусть единица означает true, а ноль - false
				if (Bool_Null == true)
				{
					Буфер[0] = 1;
				}
				else
				{
					Буфер[0] = 0;
				}
			}

			// Иначе - Bool_Null равен null
			else
			{
				// Отправляем пустой пакет - байтовый массив нулевой длины
				Буфер = Пустой_Пакет;
			}




			await Отправить_Async(Буфер);
		}
	}
}
