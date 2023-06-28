using System;
using Потоки;

namespace Криптография
{
	public
	static
	partial
	class
	RIPEMD160
	{
		private
		static
		Конкурентный_Пул<System.Security.Cryptography.RIPEMD160>
		пул = null;




		/// <summary>
		/// Пул вычислителей RIPEMD160
		/// </summary>
		private
		static
		Конкурентный_Пул<System.Security.Cryptography.RIPEMD160>
		Пул
		{
			get
			{
				if (пул == null)
				{
					пул = new Конкурентный_Пул<System.Security.Cryptography.RIPEMD160>();
				}




				return
				пул;
			}
		}




		/// <summary>
		/// Получает вычислитель RIPEMD160 - берёт из пула или создаёт новый
		/// </summary>
		private
		static
		System.Security.Cryptography.RIPEMD160
		Получить_Вычислитель()
		{
			/* Берём вычислитель из пула, если пул пустой - создаём */

			System.Security.Cryptography.RIPEMD160
			Вычислитель;




			if (Пул.Получить(out Вычислитель) == false)
			{
				Вычислитель = System.Security.Cryptography.RIPEMD160.Create();
			}




			return
			Вычислитель;
		}




		/// <summary>
		/// Возвращает вычислитель RIPEMD160 в пул
		/// </summary>
		private
		static
		void
		Вернуть_Вычислитель(System.Security.Cryptography.RIPEMD160 Вычислитель)
		{
			Пул.Вернуть(Вычислитель);
		}
	}
}
