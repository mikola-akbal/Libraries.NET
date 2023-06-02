namespace Криптография
{
	public
	partial
	class
	Зашифрованный_Канал
	{
		private byte[] Поле_Пустого_Пакета;

		/// <summary>
		/// Пустой Пакет - байтовый массив нулевой длины
		/// </summary>
		private byte[] Пустой_Пакет
		{
			get
			{
				if (Поле_Пустого_Пакета == null)
				{
					Поле_Пустого_Пакета = new byte[0];
				}

				return Поле_Пустого_Пакета;
			}
		}
	}
}
