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
		/// Принимает bool? через Зашифрованный Канал.
		/// Возвращает принятый bool?.
		/// </summary>
		public
		async
		Task<bool?>
		Принять_Bool_Null_Async()
		{
			byte[] Буфер = new byte[1];

			int Длина = await Принять_Async(Буфер);

			// Если получен один байт
			if (Длина == 1)
			{
				// Единица означает true
				if (Буфер[0] == 1)
				{
					return true;
				}

				// Ноль означает false
				else if (Буфер[0] == 0)
				{
					return false;
				}

				// Другие значения - ошибка
				else
				{
					throw new ArgumentOutOfRangeException($"При приёме bool? получено неизвестное численное значение ({Буфер[0]})");
				}
			}

			// Иначе - получен пустой пакет
			else
			{
				// Пустой пакет означает null, возвращаем null
				return null;
			}
		}
	}
}
