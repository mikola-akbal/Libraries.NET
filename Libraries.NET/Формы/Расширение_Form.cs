namespace Формы
{
	/// <summary>
	/// Расширение Form
	/// </summary>
	public
	static
	class
	Расширение_Form
	{
		/// <summary>
		/// Создаёт Окно Windows Текущим Потоком
		/// </summary>
		public
		static
		void
		Создать_Окно_Windows_Текущим_Потоком(this Form Form)
		{
			// Это обращение к Handle создаёт окно Windows в текущем потоке и возвращает его дескриптор
			// 
			// Без этого обращения, окно Windows остаётся НЕ созданным, и InvokeRequired будет возвращать false для любого потока.
			// Т.е. .NET Framework думает, что поток, вызвавший Show(), хочет создать окно именно в том потоке, который делает этот вызов.
			// Если это фоновый поток из пула потоков, то он не имеет цикла выборки сообщений, и окно зависает.
			// 
			// Создание окна Windows сразу конструктором неудобно тем, что это происходит ДО применения свойств Формы,
			// и окно создаётся в положении DefaultLocation вместо CenterScreen
			// 
			// Поэтому, создаём окно Главным Потоком, и вызываем этот метод расширения
			_ = Form.Handle;
		}




		/// <summary>
		/// Вызывает Close() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Вызвать_Close_Потоком_Которому_Принадлежит_Элемент_Управления(this Form Form)
		{
			if (Form.InvokeRequired)
			{
				Form.Invoke
				(
					new Action
					(
						()
						=>
						Form.Close()
					)
				);
			}
			else
			{
				Form.Close();
			}
		}




		/// <summary>
		/// Вызывает ShowDialog() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		DialogResult
		Вызвать_ShowDialog_Потоком_Которому_Принадлежит_Элемент_Управления(this Form Form)
		{
			if (Form.InvokeRequired)
			{
				return
				(DialogResult)
				Form.Invoke
				(
					new Func<DialogResult>
					(
						()
						=>
						Form.ShowDialog()
					)
				);
			}
			else
			{
				return
				Form.ShowDialog();
			}
		}




		/// <summary>
		/// Получает свойство WindowState потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		FormWindowState
		Получить_Свойство_WindowState_Потоком_Которому_Принадлежит_Элемент_Управления(this Form Form)
		{
			if (Form.InvokeRequired)
			{
				return
				(FormWindowState)
				Form.Invoke
				(
					new Func<FormWindowState>
					(
						()
						=>
						Form.WindowState
					)
				);
			}
			else
			{
				return
				Form.WindowState;
			}
		}




		/// <summary>
		/// Устанавливает свойство WindowState потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Установить_Свойство_WindowState_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this Form Form,
			FormWindowState Состояние
		)
		{
			if (Form.InvokeRequired)
			{
				Form.Invoke
				(
					new Action
					(
						()
						=>
						Form.WindowState =
						Состояние
					)
				);
			}
			else
			{
				Form.WindowState =
				Состояние;
			}
		}
	}
}
