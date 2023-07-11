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




		private
		static
		DateTime?
		начало_эпохи_unix_utc =
		null;




		/// <summary>
		/// Возвращает начало "Эпохи Unix" UTC - 00:00:00.0000000, January 1, 1970
		/// </summary>
		private
		static
		DateTime
		Начало_Эпохи_Unix_Utc
		{
			get
			{
				if (начало_эпохи_unix_utc == null)
				{
					начало_эпохи_unix_utc =
					DateTime.Parse("1970-01-01T00:00:00.0000000Z");
				}




				return
				(DateTime)начало_эпохи_unix_utc;
			}
		}




		/// <summary>
		/// Возвращает время Unix - количество секунд, прошедших с 01.01.1970
		/// </summary>
		public
		static
		Int64
		Во_Время_Unix(this DateTime DateTime)
		{
			switch (DateTime.Kind)
			{
				case
				DateTimeKind.Unspecified:
					{
						throw
						new
						ArgumentException("DateTime.Kind == DateTimeKind.Unspecified");
					}

				case
				DateTimeKind.Utc:
					{
						return
						(Int64)
						Math.Round
						((DateTime - Начало_Эпохи_Unix_Utc).TotalSeconds);
					}

				case
				DateTimeKind.Local:
					{
						DateTime =
						DateTime.ToUniversalTime();




						return
						(Int64)
						Math.Round
						((DateTime - Начало_Эпохи_Unix_Utc).TotalSeconds);
					}

				default:
					{
						throw
						new
						ArgumentException($"Неизвестный DateTime.Kind: {DateTime.Kind}");
					}
			}
		}




		/// <summary>
		/// Возвращает время DateTime, сформированное из указанного времени Unix
		/// </summary>
		public
		static
		DateTime
		Из_Времени_Unix_В_DateTime_Utc(Int64 Int64)
		{
			return
			Начало_Эпохи_Unix_Utc.AddSeconds(Int64);
		}
	}
}
