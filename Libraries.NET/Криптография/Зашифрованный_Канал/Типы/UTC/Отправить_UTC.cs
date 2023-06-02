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
		/// Отправляет Время UTC через Зашифрованный Канал.
		/// Если передан DateTime с типом, отличающимся от UTC, выбрасывает ArgumentException.
		/// </summary>
		/// 
		/// <param name="UTC">
		/// Время UTC, которое нужно отправить.
		/// UTC.Kind должно быть равно DateTimeKind.Utc.
		/// </param>
		public async Task Отправить_UTC_Async(DateTime UTC)
		{
			if (UTC.Kind != DateTimeKind.Utc)
			{
				throw new ArgumentException($"Вид времени должен быть UTC, а передан {UTC.Kind}");
			}




			// Создаём буфер для пакета - отправляем только число тиков
			byte[] Буфер = new byte[sizeof(Int64)];

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					*(Int64 *)Указатель_На_Буфер = UTC.Ticks;
				}
			}

			await Отправить_Async(Буфер);
		}
	}
}
