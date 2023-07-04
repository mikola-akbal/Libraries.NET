using System;
using System.IO;
using System.Text;
using System.Threading;




namespace Утилиты
{
	public
	static
	partial
	class
	Журнал
	{
		/// <summary>
		/// Записывает Сообщение в Журнал
		/// </summary>
		/// 
		/// <remarks>
		/// Съедает все исключения, возникающие в этом методе
		/// </remarks>
		public
		static
		void
		Сообщение(string Сообщение)
		{
			try
			{
				if (Сообщение == null)
				{
					Сообщение =
					String.Empty;
				}




				var
				Строитель_Строки =
				new StringBuilder(500 + Сообщение.Length);




				var
				Сейчас =
				DateTime.Now;

				Строитель_Строки.Append($"{Сейчас.ToString("yyyy.MM.dd HH:mm:ss.fff")} - ");

				Строитель_Строки.Append($"ManagedThread {Thread.CurrentThread.ManagedThreadId} - ");

				Строитель_Строки.Append(Сообщение);

				Строитель_Строки.Append("\r\n");




				string
				Запись =
				Строитель_Строки.ToString();




				byte[]
				Байты_Записи =
				Encoding.UTF8.GetBytes(Запись);




				Семафор.Занять();

				try
				{
					Старые_Записи.Если_Файл_Слишком_Большой_Удалить();




					using
					(
						var
						Файловый_Поток =
						new FileStream
						(
							path:			Файл,
							mode:			FileMode.Append,
							access:			FileAccess.Write,
							share:			FileShare.Read,
							bufferSize:		4096
						)
					)
					{
						if (Файловый_Поток.Length == 0)
						{
							Файловый_Поток.Записать(Маркер_Кодировки_Uni_8);
						}




						Файловый_Поток.Записать(Байты_Записи);
					}
				}
				finally
				{
					Семафор.Освободить();
				}
			}
			catch (Exception)
			{
				// Съедаем все исключения
			}
		}
	}
}
