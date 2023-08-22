namespace
Формы
{
	public
	static
	partial
	class
	Расширение_Control
	{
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
	}
}
