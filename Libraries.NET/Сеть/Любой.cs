using System.Net;

namespace Сеть
{
	/// <summary>
	/// Любые адреса IPv4 и IPv6.
	/// При обращении к свойствам создаются новые экземпляры объектов.
	/// </summary>
	public static class Любой
	{
		public static class IPv4
		{
			/// <summary>
			/// Любой адрес IPv4
			/// </summary>
			public static IPAddress Адрес
			{
				get
				{
					return new IPAddress(new byte[4]);
				}
			}

			/// <summary>
			/// Любая конечная точка IPv4
			/// </summary>
			public static IPEndPoint Конечная_Точка
			{
				get
				{
					return new IPEndPoint(Адрес, Порт);
				}
			}
		}

		public static class IPv6
		{
			/// <summary>
			/// Любой адрес IPv6
			/// </summary>
			public static IPAddress Адрес
			{
				get
				{
					return new IPAddress(new byte[16]);
				}
			}

			/// <summary>
			/// Любая конечная точка IPv6
			/// </summary>
			public static IPEndPoint Конечная_Точка
			{
				get
				{
					return new IPEndPoint(Адрес, Порт);
				}
			}
		}

		/// <summary>
		/// Любой порт
		/// </summary>
		public const int Порт = 0;
	}
}
