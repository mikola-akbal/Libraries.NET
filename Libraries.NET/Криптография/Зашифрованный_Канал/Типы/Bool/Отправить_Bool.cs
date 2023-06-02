using System.Threading.Tasks;




namespace Криптография
{
	public
	partial
	class
	Зашифрованный_Канал
	{
		/// <summary>
		/// Отправляет Bool через Зашифрованный Канал
		/// </summary>
		/// 
		/// <param name="Bool">Bool, который нужно отправить</param>
		public async Task Отправить_Bool_Async(bool Bool)
		{
			// Создаём буфер для Bool
			byte[] Буфер = new byte[1];

			// Пусть единица означает true, а ноль - false
			if (Bool)
			{
				Буфер[0] = 1;
			}
			else
			{
				Буфер[0] = 0;
			}




			await Отправить_Async(Буфер);
		}
	}
}
