using System;




namespace Утилиты
{
	/// <summary>
	/// Расширение DateTime
	/// </summary>
	public
	static
	class
	Расширение_DateTime
	{
		/// <summary>
		/// Возвращает дату и время в стандартном формате - yyyy.MM.dd HH:mm:ss
		/// </summary>
		public
		static
		string
		В_Строку(this DateTime DateTime)
		{
			return
			DateTime.ToString("yyyy.MM.dd HH:mm:ss");
		}




		/// <summary>
		/// Возвращает "Эпоху Unix" - 00:00:00.0000000 UTC, January 1, 1970
		/// </summary>
		/// 
		/// <remarks>
		/// UTC
		/// </remarks>
		private
		static
		readonly
		DateTime
		Эпоха_Unix =
		DateTime.Parse("1970-01-01T00:00:00.0000000Z");




		/// <summary>
		/// Возвращает время Unix - количество секунд, прошедших с 01.01.1970
		/// </summary>
		public
		static
		Int64
		Во_Время_Unix(this DateTime DateTime)
		{
			// Считаем, что DateTimeKind.Unspecified - это UTC

			if (DateTime.Kind == DateTimeKind.Local)
			{
				DateTime = DateTime.ToUniversalTime();
			}

			return
			(Int64)((DateTime - Эпоха_Unix).TotalSeconds);
		}




		/// <summary>
		/// Возвращает время DateTime, сформированное из указанного времени Unix
		/// </summary>
		public
		static
		DateTime
		Из_Времени_Unix(Int64 Int64)
		{
			return
			Эпоха_Unix.AddSeconds(Int64);
		}
	}
}
