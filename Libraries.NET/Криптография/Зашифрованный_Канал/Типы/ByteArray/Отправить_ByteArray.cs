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
		/// Отправляет байтовый массив (не равный null) через Зашифрованный Канал
		/// </summary>
		/// 
		/// <param name="ByteArray">Байтовый массив, который нужно отправить, не может быть равен null</param>
		public async Task Отправить_ByteArray_Async(byte[] ByteArray)
		{
			// Если байтовый массив равен null
			if (ByteArray == null)
			{
				// Выбрасываем исключение
				throw new ArgumentNullException("ByteArray равен null");
			}

			// Отправляем
			await Отправить_Async(ByteArray);
		}
	}
}
