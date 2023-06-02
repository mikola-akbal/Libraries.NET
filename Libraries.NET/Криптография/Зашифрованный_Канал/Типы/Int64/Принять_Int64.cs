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
		/// Принимает Int64 через Зашифрованный Канал.
		/// Возвращает принятый Int64.
		/// </summary>
		public
		async
		Task<Int64>
		Принять_Int64_Async()
		{
			byte[] Буфер = new byte[sizeof(Int64)];

			int Длина = await Принять_Async(Буфер);

			// Если длина принятых данных не равна длине Int64 - это ошибка коммуникации
			if (Длина != sizeof(Int64))
			{
				throw new ArgumentOutOfRangeException($"При приёме Int64 вместо {sizeof(Int64)} байт получено {Длина} байт");
			}




			Int64 Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(Int64 *)Указатель_На_Буфер;
				}
			}




			return Число;
		}
	}
}
