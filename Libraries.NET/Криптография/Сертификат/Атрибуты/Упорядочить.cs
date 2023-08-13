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
		Атрибуты_
		{
			private
			void
			Упорядочить()
			{
				Атрибуты.Sort(Порядок_Атрибутов);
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
