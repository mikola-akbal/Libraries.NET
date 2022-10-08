using Потоки;

namespace Криптография
{
	public partial class Зашифрованный_Канал
	{
		/// <summary>
		/// Пул AES256_Random_Delta
		/// </summary>
		private static readonly Конкурентный_Пул<AES256_Random_Delta> Пул_AES256_Random_Delta = new Конкурентный_Пул<AES256_Random_Delta>();

		/// <summary>
		/// Выдаёт AES256_Random_Delta - берёт из пула или создаёт новый
		/// </summary>
		private static AES256_Random_Delta Выдать_AES256_Random_Delta()
		{
			/* Берём AES256_Random_Delta из пула, если пул пустой - создаём */

			AES256_Random_Delta AES256_Random_Delta;

			if (!Пул_AES256_Random_Delta.Выдать(out AES256_Random_Delta))
			{
				AES256_Random_Delta = new AES256_Random_Delta();
			}

			return AES256_Random_Delta;
		}
	}
}
