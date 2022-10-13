using System.Net.Sockets;

namespace Сеть
{
	public partial class Сокет
	{
		/// <summary>
		/// Привязывает сокет к произвольной локальной точке
		/// </summary>
		public void Привязать()
		{
			if (AddressFamily == AddressFamily.InterNetwork)
			{
				Bind(Любой.IPv4.Конечная_Точка);
			}
			// InterNetworkV6
			else
			{
				Bind(Любой.IPv6.Конечная_Точка);
			}
		}
	}
}
