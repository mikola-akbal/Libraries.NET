namespace
Криптография
{
	public
	partial
	class
	Сертификат
	{
		private
		static
		Guid?
		идентификатор =
		null;




		/// <summary>
		/// Идентификатор Сертификата
		/// </summary>
		/// 
		/// <remarks>
		/// Guid, находящийся в начале тела (файла), и сообщающий о том, что это Сертификат
		/// </remarks>
		private
		static
		Guid
		Идентификатор
		{
			get
			{
				if (идентификатор == null)
				{
					идентификатор =
					Guid.Parse("{7C99AE4D-824D-49E7-B26B-1238EC1C922A}");
				}




				return
				(Guid)
				идентификатор;
			}
		}
	}
}
