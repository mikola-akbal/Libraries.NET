using System;
using Потоки;

namespace Криптография
{
	public partial class SHA256
	{
		/// <summary>
		/// Пул вычислителей SHA256
		/// </summary>
		private readonly Конкурентный_Пул<System.Security.Cryptography.SHA256> Пул = new Конкурентный_Пул<System.Security.Cryptography.SHA256>();




		/// <summary>
		/// Выдаёт вычислитель SHA256 - берёт из пула или создаёт новый
		/// </summary>
		private System.Security.Cryptography.SHA256 Выдать_SHA256()
		{
			/* Берём SHA256 из пула, если пул пустой - создаём */

			System.Security.Cryptography.SHA256 SHA256;

			if (!Пул.Выдать(out SHA256))
			{
				SHA256 = System.Security.Cryptography.SHA256.Create();
			}

			return SHA256;
		}
	}
}
