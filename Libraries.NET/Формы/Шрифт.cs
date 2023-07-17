namespace Формы
{
	/// <summary>
	/// Шрифт
	/// </summary>
	public
	static
	class
	Шрифт
	{
		private
		static
		Font
		стандартный =
		null;




		/// <summary>
		/// Стандартный шрифт
		/// </summary>
		public
		static
		Font
		Стандартный
		{
			get
			{
				if (стандартный == null)
				{
					стандартный =
					new Font
					(
						familyName:		"Courier New",
						emSize:			11.25F,
						style:			FontStyle.Bold,
						unit:			GraphicsUnit.Point,
						gdiCharSet:		((byte)(204))
					);
				}




				return
				стандартный;
			}
		}
	}
}
