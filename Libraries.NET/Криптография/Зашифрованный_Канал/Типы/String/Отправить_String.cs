using System;
using System.Text;
using System.Threading.Tasks;




namespace Криптография
{
	public
	partial
	class
	Зашифрованный_Канал
	{
		/// <summary>
		/// Отправляет строку (не равную null) через Зашифрованный Канал
		/// </summary>
		/// 
		/// <param name="String">Строка, которую нужно отправить, не может быть равна null</param>
		public async Task Отправить_String_Async(String String)
		{
			// Если строка равна null
			if (String == null)
			{
				// Выбрасываем исключение
				throw new ArgumentNullException("Строка не может быть равна null");
			}

			// Получаем байты строки в кодировке UTF-8 - для меньшего объёма передаваемых данных
			byte[] Байты = Encoding.UTF8.GetBytes(String);

			// Отправляем
			await Отправить_Async(Байты);
		}
	}
}
