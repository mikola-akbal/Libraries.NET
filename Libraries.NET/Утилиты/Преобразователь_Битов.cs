namespace Утилиты
{
	/// <summary>
	/// Преобразователь битов
	/// </summary>
	public
	static
	class
	Преобразователь_Битов
	{
		/// <summary>
		/// Преобразует первые 2 байта (Little-Endian) указанного Буфера в Int16 и возвращает это значение
		/// </summary>
		public
		static
		Int16
		В_Int16(byte[] Буфер)
		{
			return
			BitConverter.ToInt16
			(
				value:			Буфер,
				startIndex:		0
			);
		}




		/// <summary>
		/// Преобразует первые 2 байта (Little-Endian) указанного Буфера в UInt16 и возвращает это значение
		/// </summary>
		public
		static
		UInt16
		В_UInt16(byte[] Буфер)
		{
			return
			BitConverter.ToUInt16
			(
				value:			Буфер,
				startIndex:		0
			);
		}




		/// <summary>
		/// Преобразует первые 4 байта (Little-Endian) указанного Буфера в Int32 и возвращает это значение
		/// </summary>
		public
		static
		Int32
		В_Int32(byte[] Буфер)
		{
			return
			BitConverter.ToInt32
			(
				value:			Буфер,
				startIndex:		0
			);
		}




		/// <summary>
		/// Преобразует первые 4 байта (Little-Endian) указанного Буфера в UInt32 и возвращает это значение
		/// </summary>
		public
		static
		UInt32
		В_UInt32(byte[] Буфер)
		{
			return
			BitConverter.ToUInt32
			(
				value:			Буфер,
				startIndex:		0
			);
		}




		/// <summary>
		/// Преобразует первые 8 байт (Little-Endian) указанного Буфера в Int64 и возвращает это значение
		/// </summary>
		public
		static
		Int64
		В_Int64(byte[] Буфер)
		{
			return
			BitConverter.ToInt64
			(
				value:			Буфер,
				startIndex:		0
			);
		}




		/// <summary>
		/// Преобразует первые 8 байт (Little-Endian) указанного Буфера в UInt64 и возвращает это значение
		/// </summary>
		public
		static
		UInt64
		В_UInt64(byte[] Буфер)
		{
			return
			BitConverter.ToUInt64
			(
				value:			Буфер,
				startIndex:		0
			);
		}




		/// <summary>
		/// Преобразует 16 байт (Little-Endian) в указанном Буфере с указанным смещением в Guid и возвращает это значение
		/// </summary>
		public
		static
		Guid
		В_Guid
		(
			byte[] Буфер,
			Int32 Смещение
		)
		{
			byte[]
			Байты_Guid =
			Буфер.Подмассив
			(
				Смещение:	Смещение,
				Длина:		16
			);




			var
			Guid =
			new Guid(Байты_Guid);




			return
			Guid;
		}




		/// <summary>
		/// Преобразует первые 16 байт (Little-Endian) указанного Буфера в Guid и возвращает это значение
		/// </summary>
		public
		static
		Guid
		В_Guid(byte[] Буфер)
		{
			return
			В_Guid
			(
				Буфер:		Буфер,
				Смещение:	0
			);
		}
	}
}
