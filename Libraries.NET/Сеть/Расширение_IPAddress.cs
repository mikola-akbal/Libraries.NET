using System;
using System.Net;
using System.Net.Sockets;
using Утилиты;




namespace Сеть
{
	/// <summary>
	/// Расширение IPAddress
	/// </summary>
	public
	static
	class
	Расширение_IPAddress
	{
		/// <summary>
		/// Возвращает bool - одинаковы ли Этот адрес и Сравниваемый
		/// </summary>
		/// 
		/// <remarks>
		/// Два адреса одинаковы, если принадлежат одному семейству адресов,
		/// и имеют одинаковое содержание всех байтов адреса.
		/// 
		/// Метод реализован только для IPv4 и IPv6.
		/// Для других семейств адресов выбрасывает ArgumentException.
		/// </remarks>
		public
		static
		bool
		Одинаковый
		(
			this IPAddress Этот,
			IPAddress Сравниваемый
		)
		{
			if (Этот.AddressFamily != AddressFamily.InterNetwork &&
				Этот.AddressFamily != AddressFamily.InterNetworkV6)
			{
				throw
				new
				ArgumentException($"Предусмотрены адреса только IPv4 и IPv6. Встречен {Этот.AddressFamily}.");
			}

			if (Сравниваемый.AddressFamily != AddressFamily.InterNetwork &&
				Сравниваемый.AddressFamily != AddressFamily.InterNetworkV6)
			{
				throw
				new
				ArgumentException($"Предусмотрены адреса только IPv4 и IPv6. Встречен {Сравниваемый.AddressFamily}.");
			}




			// Разные семейства адресов
			if (Этот.AddressFamily != Сравниваемый.AddressFamily)
			{
				return false; // Адреса не равны
			}

			var Семейство_Адресов = Этот.AddressFamily; // Одинаковое семейство адресов




			int Длина_Адреса; // Одинаковая длина адреса

			if (Семейство_Адресов == AddressFamily.InterNetwork)
			{
				Длина_Адреса = 4;
			}
			// InterNetworkV6
			else
			{
				Длина_Адреса = 16;
			}




			byte[] Байты_Этого = Этот.GetAddressBytes();

			byte[] Байты_Сравниваемого = Сравниваемый.GetAddressBytes();




			if (Байты_Этого.Length != Длина_Адреса)
			{
				throw
				new
				ArgumentException($"Байты_Этого.Length ({Байты_Этого.Length}) != Длина_Адреса ({Длина_Адреса})");
			}

			if (Байты_Сравниваемого.Length != Длина_Адреса)
			{
				throw
				new
				ArgumentException($"Байты_Сравниваемого.Length ({Байты_Сравниваемого.Length}) != Длина_Адреса ({Длина_Адреса})");
			}




			unsafe
			{
				fixed (byte * Указатель_На_Байты_Этого = Байты_Этого,
							  Указатель_На_Байты_Сравниваемого = Байты_Сравниваемого)
				{
					return
					Память.Одинаковая
					(
						Первая_Область:		Указатель_На_Байты_Этого,
						Вторая_Область:		Указатель_На_Байты_Сравниваемого,
						Длина:				Длина_Адреса
					);
				}
			}
		}
	}
}
