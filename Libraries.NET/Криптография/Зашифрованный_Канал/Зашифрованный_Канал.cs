using System.Net.Sockets;
using Сеть;




namespace Криптография
{
	/// <summary>
	/// Зашифрованный Канал
	/// </summary>
	public
	partial
	class
	Зашифрованный_Канал : IDisposable
	{
		/// <summary>
		/// Канал Сообщений, через который отправляются зашифрованные сообщения
		/// </summary>
		private
		readonly
		Канал_Сообщений
		Канал_Сообщений;




		/// <summary>
		/// AES256 Random Delta
		/// </summary>
		private
		readonly
		AES256_Random_Delta
		AES256_Random_Delta;




		/// <summary>
		/// Создаёт зашифрованный канал
		/// </summary>
		/// 
		/// <param name="Канал_Сообщений">Канал Сообщений, через который будут передаваться зашифрованные сообщения</param>
		/// <param name="Ключ">32-байтный ключ шифрования/дешифрования для AES256 Random Delta</param>
		public
		Зашифрованный_Канал
		(
			Канал_Сообщений Канал_Сообщений,
			byte[] Ключ
		)
		{
			if (Канал_Сообщений == null)
			{
				throw
				new
				ArgumentNullException("Канал_Сообщений == null");
			}

			if (Ключ == null)
			{
				throw
				new
				ArgumentNullException("Ключ == null");
			}




			this.Канал_Сообщений = Канал_Сообщений;

			AES256_Random_Delta = new AES256_Random_Delta(Ключ);
		}




		/// <summary>
		/// Возвращает сокет зашифрованного канала
		/// </summary>
		public
		Socket
		Сокет
		{
			get
			{
				return
				Канал_Сообщений.Сокет;
			}
		}




		/// <summary>
		/// Освобождает управляемые и неуправляемые ресурсы
		/// </summary>
		public
		void
		Dispose()
		{
			// Освобождаем управляемые и неуправляемые ресурсы
			Dispose(true);

			// Подавляем вызов финализатора сборщиком мусора для этого объекта
			// Если финализатора нет, вызов не имеет эффекта
			GC.SuppressFinalize(this);
		}

		private
		bool
		Disposed = false;

		// Если Disposing равно true, вызов произведён из Dispose()
		// Если Disposing равно false, вызов произведён из финализатора
		protected
		virtual
		void
		Dispose(bool Disposing)
		{
			if (Disposed)
			{
				return;
			}

			if (Disposing)
			{
				/* Освобождаем управляемые ресурсы */

				AES256_Random_Delta.Dispose();
			}

			/* Освобождаем неуправляемые ресурсы */

			Disposed = true;
		}
	}
}
