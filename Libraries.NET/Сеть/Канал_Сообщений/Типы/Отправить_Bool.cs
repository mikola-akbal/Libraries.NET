using System.Threading.Tasks;




namespace Сеть
{
	public
	partial
	class
	Канал_Сообщений
	{
		/// <summary>
		/// Отправляет Bool через канал сообщений
		/// </summary>
		/// 
		/// <param name="Bool">Bool, который нужно отправить</param>
		public
		async
		Task
		Отправить_Bool_Async(bool Bool)
		{
			byte[] Буфер = new byte[1];

			// Пусть единица означает true, а ноль - false
			if (Bool == true)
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
