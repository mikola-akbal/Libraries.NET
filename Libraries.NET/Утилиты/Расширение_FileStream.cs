using System.IO;
using System.Threading.Tasks;




namespace Утилиты
{
	/// <summary>
	/// Расширение FileStream
	/// </summary>
	public
	static
	class
	Расширение_FileStream
	{
		/// <summary>
		/// Асинхронно записывает последовательность байтов в текущий поток
		/// и перемещает текущую позицию в потоке на число записанных байтов
		/// </summary>
		public
		static
		async
		Task
		Записать_Async
		(
			this FileStream FileStream,
			byte[] Буфер
		)
		{
			await
			FileStream.WriteAsync
			(
				buffer:		Буфер,
				offset:		0,
				count:		Буфер.Length
			);
		}




		/// <summary>
		/// Записывает последовательность байтов в текущий поток
		/// и перемещает текущую позицию в потоке на число записанных байтов
		/// </summary>
		public
		static
		void
		Записать
		(
			this FileStream FileStream,
			byte[] Буфер
		)
		{
			FileStream.Write
			(
				buffer:		Буфер,
				offset:		0,
				count:		Буфер.Length
			);
		}




		/// <summary>
		/// Асинхронно читает и перемещает текущую позицию в потоке на число прочитанных байтов.
		/// Возвращает число прочитанных байтов.
		/// </summary>
		public
		static
		async
		Task<int>
		Прочитать_Async
		(
			this FileStream FileStream,
			byte[] Буфер
		)
		{
			return
			await
			FileStream.ReadAsync
			(
				buffer:		Буфер,
				offset:		0,
				count:		Буфер.Length
			);
		}




		/// <summary>
		/// Читает и перемещает текущую позицию в потоке на число прочитанных байтов.
		/// Возвращает число прочитанных байтов.
		/// </summary>
		public
		static
		int
		Прочитать
		(
			this FileStream FileStream,
			byte[] Буфер
		)
		{
			return
			FileStream.Read
			(
				buffer:		Буфер,
				offset:		0,
				count:		Буфер.Length
			);
		}
	}
}
