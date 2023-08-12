using System.Security.Cryptography;
using Утилиты;




namespace Криптография
{
	public
	partial
	class
	Сертификат
	{
		private
		static
		partial
		class
		Сериализация
		{
			public
			static
			partial
			class
			Открытые_Ключи
			{
				/// <summary>
				/// Сериализует Открытые Ключи
				/// </summary>
				public
				static
				Дерево_Байтов
				В_Дерево_Байтов(RSAParameters Открытые_Ключи)
				{
					if (Открытые_Ключи.Exponent == null)
					{
						throw
						new
						ArgumentNullException("Открытые_Ключи.Exponent == null");
					}

					if (Открытые_Ключи.Modulus == null)
					{
						throw
						new
						ArgumentNullException("Открытые_Ключи.Modulus == null");
					}




					var
					Дерево_Байтов =
					new Дерево_Байтов
					(
						Начальная_Ёмкость: 1        // Exponent
										 + 1        // Modulus
					);




					Дерево_Байтов.Добавить_В_Конец(Утилиты.Сериализация.Массив_Байтов.В_Дерево_Байтов(Открытые_Ключи.Exponent));

					Дерево_Байтов.Добавить_В_Конец(Утилиты.Сериализация.Массив_Байтов.В_Дерево_Байтов(Открытые_Ключи.Modulus));




					return
					Дерево_Байтов;
				}
			}
		}
	}
}
