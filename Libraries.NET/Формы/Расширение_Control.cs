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
		/// Вызывает Show() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Вызвать_Show_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.Show()
					)
				);
			}
			else
			{
				Control.Show();
			}
		}




		/// <summary>
		/// Вызывает BringToFront() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Вызвать_BringToFront_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.BringToFront()
					)
				);
			}
			else
			{
				Control.BringToFront();
			}
		}




		/// <summary>
		/// Получает свойство Text потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		string
		Получить_Свойство_Text_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				return
				(string)
				Control.Invoke
				(
					new Func<string>
					(
						()
						=>
						Control.Text
					)
				);
			}
			else
			{
				return
				Control.Text;
			}
		}




		/// <summary>
		/// Устанавливает свойство Text потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Установить_Свойство_Text_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this Control Control,
			string Текст
		)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.Text =
						Текст
					)
				);
			}
			else
			{
				Control.Text =
				Текст;
			}
		}




		/// <summary>
		/// Получает свойство Enabled потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		bool
		Получить_Свойство_Enabled_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				return
				(bool)
				Control.Invoke
				(
					new Func<bool>
					(
						()
						=>
						Control.Enabled
					)
				);
			}
			else
			{
				return
				Control.Enabled;
			}
		}




		/// <summary>
		/// Устанавливает свойство Enabled потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Установить_Свойство_Enabled_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this Control Control,
			bool Доступность
		)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.Enabled =
						Доступность
					)
				);
			}
			else
			{
				Control.Enabled =
				Доступность;
			}
		}




		/// <summary>
		/// Получает свойство Visible потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		bool
		Получить_Свойство_Visible_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				return
				(bool)
				Control.Invoke
				(
					new Func<bool>
					(
						()
						=>
						Control.Visible
					)
				);
			}
			else
			{
				return
				Control.Visible;
			}
		}




		/// <summary>
		/// Устанавливает свойство Visible потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Установить_Свойство_Visible_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this Control Control,
			bool Видимость
		)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.Visible =
						Видимость
					)
				);
			}
			else
			{
				Control.Visible =
				Видимость;
			}
		}




		/// <summary>
		/// Получает свойство ForeColor потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		Color
		Получить_Свойство_ForeColor_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				return
				(Color)
				Control.Invoke
				(
					new Func<Color>
					(
						()
						=>
						Control.ForeColor
					)
				);
			}
			else
			{
				return
				Control.ForeColor;
			}
		}




		/// <summary>
		/// Устанавливает свойство ForeColor потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Установить_Свойство_ForeColor_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this Control Control,
			Color Цвет
		)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.ForeColor =
						Цвет
					)
				);
			}
			else
			{
				Control.ForeColor =
				Цвет;
			}
		}




		/// <summary>
		/// Получает свойство BackgroundImage потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		Image
		Получить_Свойство_BackgroundImage_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				return
				(Image)
				Control.Invoke
				(
					new Func<Image>
					(
						()
						=>
						Control.BackgroundImage
					)
				);
			}
			else
			{
				return
				Control.BackgroundImage;
			}
		}




		/// <summary>
		/// Устанавливает свойство BackgroundImage потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Установить_Свойство_BackgroundImage_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this Control Control,
			Image Фоновое_Изображение
		)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.BackgroundImage =
						Фоновое_Изображение
					)
				);
			}
			else
			{
				Control.BackgroundImage =
				Фоновое_Изображение;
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
			var
			Поток_В_Памяти =
			new MemoryStream(Байтовый_Массив);




			return
			Image.FromStream(Поток_В_Памяти);
		}




		/// <summary>
		/// Создаёт из байтового массива изображение и
		/// устанавливает свойство BackgroundImage потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Установить_Свойство_BackgroundImage_Потоком_Которому_Принадлежит_Элемент_Управления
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
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.BackgroundImage =
						Изображение
					)
				);
			}
			else
			{
				Control.BackgroundImage =
				Изображение;
			}
		}




		/// <summary>
		/// Вызывает Focus() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		bool
		Вызвать_Focus_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				return
				(bool)
				Control.Invoke
				(
					new Func<bool>
					(
						()
						=>
						Control.Focus()
					)
				);
			}
			else
			{
				return
				Control.Focus();
			}
		}




		/// <summary>
		/// Вызывает SuspendLayout() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Вызвать_SuspendLayout_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.SuspendLayout()
					)
				);
			}
			else
			{
				Control.SuspendLayout();
			}
		}




		/// <summary>
		/// Вызывает ResumeLayout() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Вызвать_ResumeLayout_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.ResumeLayout()
					)
				);
			}
			else
			{
				Control.ResumeLayout();
			}
		}




		/// <summary>
		/// Вызывает ResumeLayout() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Вызвать_ResumeLayout_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this Control Control,
			bool performLayout
		)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.ResumeLayout(performLayout)
					)
				);
			}
			else
			{
				Control.ResumeLayout(performLayout);
			}
		}




		/// <summary>
		/// Вызывает PerformLayout() потоком, которому принадлежит элемент управления
		/// </summary>
		public
		static
		void
		Вызвать_PerformLayout_Потоком_Которому_Принадлежит_Элемент_Управления(this Control Control)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						Control.PerformLayout()
					)
				);
			}
			else
			{
				Control.PerformLayout();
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
		/// Устанавливает подсказку потоком, которому принадлежит элемент управления
		/// </summary>
		/// 
		/// <remarks>
		/// Вероятно, следует доделать
		/// </remarks>
		public
		static
		void
		Установить_Подсказку_Потоком_Которому_Принадлежит_Элемент_Управления
		(
			this Control Control,
			string Подсказка
		)
		{
			if (Control.InvokeRequired)
			{
				Control.Invoke
				(
					new Action
					(
						()
						=>
						установить_подсказку
						(
							Control,
							Подсказка
						)
					)
				);
			}
			else
			{
				установить_подсказку
				(
					Control,
					Подсказка
				);
			}
		}
	}
}
