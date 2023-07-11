using Потоки;




namespace Криптография
{
	public
	static
	partial
	class
	SHA256
	{
		private
		static
		Конкурентный_Пул<System.Security.Cryptography.SHA256>
		пул =
		null;




		/// <summary>
		/// Пул вычислителей SHA256
		/// </summary>
		private
		static
		Конкурентный_Пул<System.Security.Cryptography.SHA256>
		Пул
		{
			get
			{
				if (пул == null)
				{
					пул =
					new Конкурентный_Пул<System.Security.Cryptography.SHA256>();
				}




				return
				пул;
			}
		}




		/// <summary>
		/// Получает вычислитель SHA256 - берёт из пула или создаёт новый
		/// </summary>
		private
		static
		System.Security.Cryptography.SHA256
		Получить_Вычислитель()
		{
			/* Берём вычислитель из пула, если пул пустой - создаём */

			System.Security.Cryptography.SHA256
			Вычислитель;




			if (Пул.Получить(out Вычислитель) == false)
			{
				Вычислитель =
				System.Security.Cryptography.SHA256.Create();
			}




			return
			Вычислитель;
		}




		/// <summary>
		/// Возвращает вычислитель SHA256 в пул
		/// </summary>
		private
		static
		void
		Вернуть_Вычислитель(System.Security.Cryptography.SHA256 Вычислитель)
		{
			Пул.Вернуть(Вычислитель);
		}
	}
}
