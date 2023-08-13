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
			private
			void
			Упорядочить()
			{
				атрибуты.Sort(Порядок_Атрибутов);
			}




			private
			static
			int
			Порядок_Атрибутов
			(
				Атрибут Первый,
				Атрибут Второй
			)
			{
				return
				string.Compare
				(
					strA:				Первый.Имя,
					strB:				Второй.Имя,
					comparisonType:		StringComparison.InvariantCulture
				);
			}
		}
	}
}
