using System.Threading.Tasks;

namespace Сеть
{
	public
	partial
	class
	Канал_Сообщений
	{
		/// <summary>
		/// Отправляет Bool через Канал Сообщений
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

			/* Установка в 0 избыточна - это значение инициализации */

			//else
			//{
			//	Буфер[0] = 0;
			//}

			// Отправляем
			await Отправить_Async(Буфер);
		}
	}
}
