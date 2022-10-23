using System;
using System.Net;
using System.Net.Sockets;
using Утилиты;

namespace Сеть
{
	/// <summary>
	/// Расширение IPAddress
	/// </summary>
	public static class Расширение_IPAddress
	{
		/// <summary>
		/// Возвращает bool - равен ли этот адрес указанному численно
		/// </summary>
		/// 
		/// <remarks>
		/// Численное сравнение байтов адреса.
		/// Метод реализован только для IPv4 и IPv6.
		/// Для других семейств адресов выбрасывает ArgumentException.
		/// </remarks>
		public static bool Равен_Численно(this IPAddress Текущий, IPAddress Сравниваемый)
		{
			if (Текущий.AddressFamily != AddressFamily.InterNetwork &&
				Текущий.AddressFamily != AddressFamily.InterNetworkV6)
			{
				throw new ArgumentException($"Предусмотрены адреса только IPv4 и IPv6. Встречен {Текущий.AddressFamily}.");
			}

			if (Сравниваемый.AddressFamily != AddressFamily.InterNetwork &&
				Сравниваемый.AddressFamily != AddressFamily.InterNetworkV6)
			{
				throw new ArgumentException($"Предусмотрены адреса только IPv4 и IPv6. Встречен {Сравниваемый.AddressFamily}.");
			}




			if (Текущий.AddressFamily != Сравниваемый.AddressFamily)
			{
				return false;
			}

			var Семейство_Адресов = Текущий.AddressFamily;




			byte[] Байты_Текущего_Адреса = Текущий.GetAddressBytes();

			byte[] Байты_Сравниваемого_Адреса = Сравниваемый.GetAddressBytes();




			if (Семейство_Адресов == AddressFamily.InterNetwork)
			{
				if (Байты_Текущего_Адреса.Length != 4 ||
					Байты_Сравниваемого_Адреса.Length != 4)
				{
					throw new ArgumentException($"Байты_Текущего_Адреса.Length != 4 || Байты_Сравниваемого_Адреса.Length != 4.");
				}
			}
			// InterNetworkV6
			else
			{
				if (Байты_Текущего_Адреса.Length != 16 ||
					Байты_Сравниваемого_Адреса.Length != 16)
				{
					throw new ArgumentException($"Байты_Текущего_Адреса.Length != 16 || Байты_Сравниваемого_Адреса.Length != 16.");
				}
			}




			if (Семейство_Адресов == AddressFamily.InterNetwork)
			{
				unsafe
				{
					fixed (byte * Указатель_На_Байты_Текущего_Адреса = Байты_Текущего_Адреса,
								  Указатель_На_Байты_Сравниваемого_Адреса = Байты_Сравниваемого_Адреса)
					{
						return Память.Одинакова
										(
											Первая_Область: Указатель_На_Байты_Текущего_Адреса,
											Вторая_Область: Указатель_На_Байты_Сравниваемого_Адреса,
											Длина: sizeof(UInt32)
										);
					}
				}
			}
			// InterNetworkV6
			else
			{
				unsafe
				{
					fixed (byte * Указатель_На_Байты_Текущего_Адреса = Байты_Текущего_Адреса,
								  Указатель_На_Байты_Сравниваемого_Адреса = Байты_Сравниваемого_Адреса)
					{
						return Память.Одинакова
										(
											Первая_Область: Указатель_На_Байты_Текущего_Адреса,
											Вторая_Область: Указатель_На_Байты_Сравниваемого_Адреса,
											Длина: 16
										);
					}
				}
			}
		}
	}
}
