namespace Криптография
{
	public
	partial
	class
	Сертификат
	{
		public
		partial
		class
		Атрибуты
		{
			Упорядочить()
			{

			}




			private
			static
			int
			Порядок_Атрибутов
			(
				string Первое,
				string Второе
			)
			{
				return
				string.Compare
				(
					strA:				Первое,
					strB:				Второе,
					comparisonType:		StringComparison.InvariantCulture
				);
			}
		}
	}
}
