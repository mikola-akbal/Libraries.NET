using Потоки;




namespace
Утилиты
{
	public
	static
	partial
	class
	Журнал
	{
		private
		static
		Семафор
		семафор =
		null;




		private
		static
		Семафор
		Семафор
		{
			get
			{
				if (семафор == null)
				{
					семафор =
					new Семафор();
				}




				return
				семафор;
			}
		}
	}
}
