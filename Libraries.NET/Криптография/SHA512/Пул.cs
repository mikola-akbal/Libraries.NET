using Потоки;




namespace Криптография
{
	public
	static
	partial
	class
	SHA512
	{
		private
		static
		Конкурентный_Пул<System.Security.Cryptography.SHA512>
		пул =
		null;




		/// <summary>
		/// Пул вычислителей SHA512
		/// </summary>
		private
		static
		Конкурентный_Пул<System.Security.Cryptography.SHA512>
		Пул
		{
			get
			{
				if (пул == null)
				{
					пул =
					new Конкурентный_Пул<System.Security.Cryptography.SHA512>();
				}




				return
				пул;
			}
		}




		/// <summary>
		/// Получает вычислитель SHA512 - берёт из пула или создаёт новый
		/// </summary>
		private
		static
		System.Security.Cryptography.SHA512
		Получить_Вычислитель()
		{
			/* Берём вычислитель из пула, если пул пустой - создаём */

			System.Security.Cryptography.SHA512
			Вычислитель;




			if (Пул.Получить(out Вычислитель) == false)
			{
				Вычислитель = System.Security.Cryptography.SHA512.Create();
			}




			return
			Вычислитель;
		}




		/// <summary>
		/// Возвращает вычислитель SHA512 в пул
		/// </summary>
		private
		static
		void
		Вернуть_Вычислитель(System.Security.Cryptography.SHA512 Вычислитель)
		{
			Пул.Вернуть(Вычислитель);
		}
	}
}
