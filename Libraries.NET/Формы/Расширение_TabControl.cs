namespace Формы
{
	/// <summary>
	/// Расширение TabControl
	/// </summary>
	public
	static
	class
	Расширение_TabControl
	{
		/// <summary>
		/// Возвращает текущую выбранную Закладку
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		TabPage
		Выбранная_Закладка(this TabControl TabControl)
		{
			if (TabControl.InvokeRequired)
			{
				return
				(TabPage)TabControl.Invoke(new Func<TabPage>(() => TabControl.SelectedTab));
			}
			else
			{
				return
				TabControl.SelectedTab;
			}
		}




		/// <summary>
		/// Задаёт текущую выбранную Закладку
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		void
		Выбранная_Закладка
		(
			this TabControl TabControl,
			TabPage Закладка
		)
		{
			if (TabControl.InvokeRequired)
			{
				TabControl.Invoke(new Action(() => TabControl.SelectedTab = Закладка));
			}
			else
			{
				TabControl.SelectedTab = Закладка;
			}
		}




		/// <summary>
		/// Удаляет Закладку из коллекции
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		void
		Удалить
		(
			this TabControl TabControl,
			TabPage Закладка
		)
		{
			if (TabControl.InvokeRequired)
			{
				TabControl.Invoke(new Action(() => TabControl.TabPages.Remove(Закладка)));
			}
			else
			{
				TabControl.TabPages.Remove(Закладка);
			}
		}




		/// <summary>
		/// Добавляет Закладку в коллекцию
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		void
		Добавить
		(
			this TabControl TabControl,
			TabPage Закладка
		)
		{
			if (TabControl.InvokeRequired)
			{
				TabControl.Invoke(new Action(() => TabControl.TabPages.Add(Закладка)));
			}
			else
			{
				TabControl.TabPages.Add(Закладка);
			}
		}
	}
}
