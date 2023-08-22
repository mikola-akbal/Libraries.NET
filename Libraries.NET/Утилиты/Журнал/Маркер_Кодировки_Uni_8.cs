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
		byte[]
		маркер_кодировки_uni_8 =
		null;




		private
		static
		byte[]
		Маркер_Кодировки_Uni_8
		{
			get
			{
				if (маркер_кодировки_uni_8 == null)
				{
					маркер_кодировки_uni_8 =
					new byte[3]
					{ 0xEF, 0xBB, 0xBF };
				}




				return
				маркер_кодировки_uni_8;
			}
		}
	}
}
