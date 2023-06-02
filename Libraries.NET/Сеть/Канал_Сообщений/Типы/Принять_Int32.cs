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
		/// Принимает Int32 через Канал Сообщений.
		/// Возвращает принятый Int32.
		/// </summary>
		public
		async
		Task<Int32>
		Принять_Int32_Async(int Таймаут)
		{
			byte[] Буфер = new byte[sizeof(Int32)];

			int Длина = await Принять_Async(Буфер);

			// Если длина принятых данных не равна длине Int32 - это ошибка коммуникации
			if (Длина != sizeof(Int32))
			{
				throw new ArgumentOutOfRangeException($"При приёме Int32 вместо {sizeof(Int32)} байт получено {Длина} байт");
			}




			Int32 Результат;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Результат = *(Int32 *)Указатель_На_Буфер;
				}
			}




			return Результат;
		}
	}
}
