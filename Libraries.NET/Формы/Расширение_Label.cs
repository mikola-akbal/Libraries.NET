namespace Формы
{
	/// <summary>
	/// Расширение Label
	/// </summary>
	public
	static
	class
	Расширение_Label
	{
		/// <summary>
		/// Устанавливает размер Label на основе текста и шрифта
		/// </summary>
		/// 
		/// <remarks>
		/// Служит для обхода бага в .NET со свойством AutoSize (игнорирует шрифт)
		/// </remarks>
		public
		static
		void
		Установить_Размер_На_Основе_Текста_И_Шрифта(this Label Label)
		{
			var
			Размер_Текста =
			TextRenderer.MeasureText
			(
				text:	Label.Text,
				font:	Label.Font
			);




			Label.Size =
			Размер_Текста;
		}
	}
}
