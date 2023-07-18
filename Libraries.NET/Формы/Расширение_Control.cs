using System.Drawing;




namespace Формы
{
	/// <summary>
	/// Расширение Control
	/// </summary>
	public
	static
	class
	Расширение_Control
	{
		/// <summary>
		/// Отображает Элемент Управления
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		void
		Отобразить(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke(new Action(() => Control.Show()));
			}
			else
			{
				Control.Show();
			}
		}




		/// <summary>
		/// Помещает Элемент Управления в начало Z-порядка
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		void
		Поместить_На_Передний_План(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke(new Action(() => Control.BringToFront()));
			}
			else
			{
				Control.BringToFront();
			}
		}




		/// <summary>
		/// Возвращает Текст, связанный с Элементом Управления
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		string
		Текст(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				return
				(string)Control.Invoke(new Func<string>(() => Control.Text));
			}
			else
			{
				return
				Control.Text;
			}
		}




		/// <summary>
		/// Задаёт Текст, связанный с Элементом Управления
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		void
		Текст
		(
			this Control Control,
			string Текст
		)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke(new Action(() => Control.Text = Текст));
			}
			else
			{
				Control.Text = Текст;
			}
		}




		/// <summary>
		/// Возвращает значение, указывающее может ли Элемент Управления отвечать на действия пользователя
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		bool
		Доступность(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				return
				(bool)Control.Invoke(new Func<bool>(() => Control.Enabled));
			}
			else
			{
				return
				Control.Enabled;
			}
		}




		/// <summary>
		/// Задаёт значение, указывающее может ли Элемент Управления отвечать на действия пользователя
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		void
		Доступность
		(
			this Control Control,
			bool Доступность
		)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke(new Action(() => Control.Enabled = Доступность));
			}
			else
			{
				Control.Enabled = Доступность;
			}
		}




		/// <summary>
		/// Возвращает значение, указывающее отображается ли Элемент Управления и все его дочерние элементы
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		bool
		Видимость(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				return
				(bool)Control.Invoke(new Func<bool>(() => Control.Visible));
			}
			else
			{
				return
				Control.Visible;
			}
		}




		/// <summary>
		/// Задаёт значение, указывающее отображается ли Элемент Управления и все его дочерние элементы
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		void
		Видимость
		(
			this Control Control,
			bool Видимость
		)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke(new Action(() => Control.Visible = Видимость));
			}
			else
			{
				Control.Visible = Видимость;
			}
		}




		/// <summary>
		/// Возвращает Фоновое Изображение, отображаемое на Элементе Управления
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		Image
		Фоновое_Изображение(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				return
				(Image)Control.Invoke(new Func<Image>(() => Control.BackgroundImage));
			}
			else
			{
				return
				Control.BackgroundImage;
			}
		}




		/// <summary>
		/// Задаёт Фоновое Изображение, отображаемое на Элементе Управления
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		void
		Фоновое_Изображение
		(
			this Control Control,
			Image Фоновое_Изображение
		)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke(new Action(() => Control.BackgroundImage = Фоновое_Изображение));
			}
			else
			{
				Control.BackgroundImage = Фоновое_Изображение;
			}
		}




		/// <summary>
		/// Создаёт из байтового массива изображение.
		/// Если Байтовый_Массив равен null, возвращает null.
		/// </summary>
		private
		static
		Image
		Создать_Изображение_Из_Байтового_Массива(byte[] Байтовый_Массив)
		{
			if (Байтовый_Массив == null)
			{
				return
				null;
			}




			/// Внимание! У этого потока нельзя вызывать Dispose()
			/// Ссылка на этот поток содержится в создаваемом изображении
			/// Если вызвать Dispose(), а впоследствии будет вызываться Image.Save(), будут возникать исключения:
			/// ExternalException: В GDI+ возникла ошибка общего вида.
			var Поток_В_Памяти = new MemoryStream(Байтовый_Массив);




			return
			Image.FromStream(Поток_В_Памяти);
		}




		/// <summary>
		/// Задаёт Фоновое Изображение, отображаемое на Элементе Управления
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		void
		Фоновое_Изображение
		(
			this Control Control,
			byte[] Фоновое_Изображение
		)
		{
			Image
			Изображение =
			Создать_Изображение_Из_Байтового_Массива(Фоновое_Изображение);




			if (Control.InvokeRequired)
			{
				Control.Invoke(new Action(() => Control.BackgroundImage = Изображение));
			}
			else
			{
				Control.BackgroundImage = Изображение;
			}
		}




		/// <summary>
		/// Устанавливает фокус ввода на Элемент Управления
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		bool
		Установить_Фокус(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				return
				(bool)Control.Invoke(new Func<bool>(() => Control.Focus()));
			}
			else
			{
				return
				Control.Focus();
			}
		}




		/// <remarks>
		/// Вызов потоком, которому принадлежит Элемент Управления
		/// </remarks>
		private
		static
		void
		установить_подсказку
		(
			Control Control,
			string Подсказка
		)
		{
			var Tool_Tip = new ToolTip();

			Tool_Tip.AutoPopDelay = 4 * 1000; // ms - как долго остаётся видимой при неподвижном указателе

			Tool_Tip.InitialDelay = 1000; // ms

			Tool_Tip.ReshowDelay = 500; // ms

			Tool_Tip.ShowAlways = true; // Показывать даже когда окно неактивно

			Tool_Tip.SetToolTip(Control, Подсказка);
		}




		/// <summary>
		/// Устанавливает Подсказку
		/// </summary>
		/// 
		/// <remarks>
		/// Вызов любым потоком
		/// </remarks>
		public
		static
		void
		Установить_Подсказку
		(
			this Control Control,
			string Подсказка
		)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke(new Action(() => установить_подсказку(Control, Подсказка)));
			}
			else
			{
				установить_подсказку(Control, Подсказка);
			}
		}
	}
}
