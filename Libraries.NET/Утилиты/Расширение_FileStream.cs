using System.IO;
using System.Threading.Tasks;

namespace Утилиты
{
	/// <summary>
	/// Расширение FileStream
	/// </summary>
	public static class Расширение_FileStream
	{
		/// <summary>
		/// Асинхронно записывает последовательность байтов в текущий поток и перемещает текущую позицию в потоке на число записанных байтов
		/// </summary>
		public static async Task Записать_Async(this FileStream FileStream, byte[] Буфер)
		{
			await FileStream.WriteAsync(Буфер, 0, Буфер.Length);
		}




		/// <summary>
		/// Записывает последовательность байтов в текущий поток и перемещает текущую позицию в потоке на число записанных байтов
		/// </summary>
		public static void Записать(this FileStream FileStream, byte[] Буфер)
		{
			FileStream.Write(Буфер, 0, Буфер.Length);
		}




		/// <summary>
		/// Асинхронно читает и перемещает текущую позицию в потоке на число прочитанных байтов.
		/// Возвращает число прочитанных байтов.
		/// </summary>
		public static async Task<int> Прочитать_Async(this FileStream FileStream, byte[] Буфер)
		{
			return await FileStream.ReadAsync(Буфер, 0, Буфер.Length);
		}




		/// <summary>
		/// Читает и перемещает текущую позицию в потоке на число прочитанных байтов.
		/// Возвращает число прочитанных байтов.
		/// </summary>
		public static int Прочитать(this FileStream FileStream, byte[] Буфер)
		{
			return FileStream.Read(Буфер, 0, Буфер.Length);
		}
	}
}
