using System;




namespace Утилиты
{
	public
	partial
	class
	Дерево_Байтов
	{
		/// <summary>
		/// Возвращает длину массива байтов, который это дерево представляет
		/// </summary>
		public
		Int32
		Длина_Массива()
		{
			Int32 Длина = 0;

			foreach (object Элемент in Список)
			{
				if (Элемент is Дерево_Байтов)
				{
					var Узел = Элемент as Дерево_Байтов;

					Длина += Узел.Длина_Массива();
				}
				else if (Элемент is byte[])
				{
					byte[] Лист = Элемент as byte[];

					Длина += Лист.Length;
				}
			}




			return Длина;
		}
	}
}
