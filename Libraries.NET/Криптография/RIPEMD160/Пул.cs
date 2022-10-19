using System;
using Потоки;

namespace Криптография
{
	public partial class RIPEMD160
	{
		/// <summary>
		/// Пул вычислителей RIPEMD160
		/// </summary>
		private readonly Конкурентный_Пул<System.Security.Cryptography.RIPEMD160> Пул = new Конкурентный_Пул<System.Security.Cryptography.RIPEMD160>();




		/// <summary>
		/// Выдаёт вычислитель RIPEMD160 - берёт из пула или создаёт новый
		/// </summary>
		private System.Security.Cryptography.RIPEMD160 Выдать_RIPEMD160()
		{
			/* Берём RIPEMD160 из пула, если пул пустой - создаём */

			System.Security.Cryptography.RIPEMD160 RIPEMD160;

			if (!Пул.Выдать(out RIPEMD160))
			{
				RIPEMD160 = System.Security.Cryptography.RIPEMD160.Create();
			}

			return RIPEMD160;
		}
	}
}
