namespace Утилиты
{
	public
	partial
	class
	Дерево_Байтов
	{
		/// <summary>
		/// Добавляет в конец списка узлов и листьев новый узел
		/// </summary>
		/// 
		/// <param name="Узел">Добавляемый узел, не может быть равен null</param>
		public
		void
		Добавить_В_Конец(Дерево_Байтов Узел)
		{
			if (Узел == null)
			{
				throw
				new
				ArgumentNullException("Узел == null");
			}




			Список.Add(Узел);
		}




		/// <summary>
		/// Добавляет в конец списка узлов и листьев новый лист
		/// </summary>
		/// 
		/// <param name="Лист">Добавляемый лист, не может быть равен null</param>
		public
		void
		Добавить_В_Конец(byte[] Лист)
		{
			if (Лист == null)
			{
				throw
				new
				ArgumentNullException("Лист == null");
			}




			Список.Add(Лист);
		}




		/// <summary>
		/// Добавляет в конец списка узлов и листьев новый лист
		/// </summary>
		/// 
		/// <param name="Лист">Добавляемый лист</param>
		public
		void
		Добавить_В_Конец(byte Лист)
		{
			Список.Add(Лист);
		}
	}
}
