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
		/// Отправляет Время UTC Nullable через Зашифрованный Канал.
		/// Если передан DateTime с типом, отличающимся от UTC, выбрасывает ArgumentException.
		/// </summary>
		/// 
		/// <param name="UTC_Null">
		/// Время UTC Nullable, которое нужно отправить.
		/// Если UTC_Null не равно null, UTC_Null.Kind должно быть равно DateTimeKind.Utc.
		/// </param>
		public async Task Отправить_UTC_Null_Async(DateTime? UTC_Null)
		{
			// Отправляемый пакет - пустой или содержащий число тиков
			byte[] Пакет;




			if (UTC_Null != null)
			{
				if (((DateTime)UTC_Null).Kind != DateTimeKind.Utc)
				{
					throw new ArgumentException($"Вид времени должен быть UTC, а передан {((DateTime)UTC_Null).Kind}");
				}




				// Создаём буфер для пакета - передаётся только число тиков
				Пакет = new byte[sizeof(Int64)];

				unsafe
				{
					fixed (byte * Указатель_На_Пакет = Пакет)
					{
						*(Int64 *)Указатель_На_Пакет = ((DateTime)UTC_Null).Ticks;
					}
				}
			}

			// Иначе - UTC_Null равен null
			else
			{
				// Отправляем пустой пакет - байтовый массив нулевой длины
				Пакет = Пустой_Пакет;
			}




			await Отправить_Async(Пакет);
		}
	}
}
