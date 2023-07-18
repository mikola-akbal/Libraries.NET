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
		Создать_Окно_Windows(this Form Form)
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
		/// Закрывает Форму
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		void
		Закрыть(this Form Form)
		{
			if (Form.InvokeRequired)
			{
				Form.Invoke(new Action(() => Form.Close()));
			}
			else
			{
				Form.Close();
			}
		}




		/// <summary>
		/// Показывает Форму как модальное диалоговое окно
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		DialogResult
		Отобразить_Диалог(this Form Form)
		{
			if (Form.InvokeRequired)
			{
				return
				(DialogResult)Form.Invoke(new Func<DialogResult>(() => Form.ShowDialog()));
			}
			else
			{
				return
				Form.ShowDialog();
			}
		}




		/// <summary>
		/// Возвращает значение, указывающее, находится ли Форма в свёрнутом, развёрнутом или обычном состоянии
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		FormWindowState
		Состояние_Окна(this Form Form)
		{
			if (Form.InvokeRequired)
			{
				return
				(FormWindowState)Form.Invoke(new Func<FormWindowState>(() => Form.WindowState));
			}
			else
			{
				return
				Form.WindowState;
			}
		}




		/// <summary>
		/// Задаёт значение, указывающее, находится ли Форма в свёрнутом, развёрнутом или обычном состоянии
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		void
		Состояние_Окна
		(
			this Form Form,
			FormWindowState Состояние
		)
		{
			if (Form.InvokeRequired)
			{
				Form.Invoke(new Action(() => Form.WindowState = Состояние));
			}
			else
			{
				Form.WindowState = Состояние;
			}
		}
	}
}
