using System;

namespace Утилиты
{
	/// <summary>
	/// Преобразователь битов
	/// </summary>
	public static class Преобразователь_Битов
	{
		/// <summary>
		/// Преобразует первые 2 байта (Little-Endian) указанного Буфера в Int16 и возвращает это значение
		/// </summary>
		public static Int16 В_Int16(byte[] Буфер)
		{
			return System.BitConverter.ToInt16(value: Буфер, startIndex: 0);
		}




		/// <summary>
		/// Преобразует первые 2 байта (Little-Endian) указанного Буфера в UInt16 и возвращает это значение
		/// </summary>
		public static UInt16 В_UInt16(byte[] Буфер)
		{
			return System.BitConverter.ToUInt16(value: Буфер, startIndex: 0);
		}




		/// <summary>
		/// Преобразует первые 4 байта (Little-Endian) указанного Буфера в Int32 и возвращает это значение
		/// </summary>
		public static Int32 В_Int32(byte[] Буфер)
		{
			return System.BitConverter.ToInt32(value: Буфер, startIndex: 0);
		}




		/// <summary>
		/// Преобразует первые 4 байта (Little-Endian) указанного Буфера в UInt32 и возвращает это значение
		/// </summary>
		public static UInt32 В_UInt32(byte[] Буфер)
		{
			return System.BitConverter.ToUInt32(value: Буфер, startIndex: 0);
		}




		/// <summary>
		/// Преобразует первые 8 байт (Little-Endian) указанного Буфера в Int64 и возвращает это значение
		/// </summary>
		public static Int64 В_Int64(byte[] Буфер)
		{
			return System.BitConverter.ToInt64(value: Буфер, startIndex: 0);
		}




		/// <summary>
		/// Преобразует первые 8 байт (Little-Endian) указанного Буфера в UInt64 и возвращает это значение
		/// </summary>
		public static UInt64 В_UInt64(byte[] Буфер)
		{
			return System.BitConverter.ToUInt64(value: Буфер, startIndex: 0);
		}
	}
}
