using System;
using Потоки;

namespace Криптография
{
	public partial class SHA512
	{
		/// <summary>
		/// Пул вычислителей SHA512
		/// </summary>
		private readonly Конкурентный_Пул<System.Security.Cryptography.SHA512> Пул = new Конкурентный_Пул<System.Security.Cryptography.SHA512>();




		/// <summary>
		/// Выдаёт вычислитель SHA512 - берёт из пула или создаёт новый
		/// </summary>
		private System.Security.Cryptography.SHA512 Выдать_SHA512()
		{
			/* Берём SHA512 из пула, если пул пустой - создаём */

			System.Security.Cryptography.SHA512 SHA512;

			if (!Пул.Выдать(out SHA512))
			{
				SHA512 = System.Security.Cryptography.SHA512.Create();
			}

			return SHA512;
		}
	}
}
