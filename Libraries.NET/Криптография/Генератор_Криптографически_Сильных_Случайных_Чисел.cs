using System.Security.Cryptography;
using Потоки;




namespace
Криптография
{
	/// <summary>
	/// Генератор криптографически сильных случайных чисел
	/// </summary>
	/// 
	/// <remarks>
	/// Использует пул RandomNumberGenerator, ускоряющий получение случайных чисел
	/// </remarks>
	public
	static
	class
	Генератор_Криптографически_Сильных_Случайных_Чисел
	{
		private
		static
		Конкурентный_Пул<RandomNumberGenerator>
		пул =
		null;




		/// <summary>
		/// Пул RandomNumberGenerator
		/// </summary>
		private
		static
		Конкурентный_Пул<RandomNumberGenerator>
		Пул
		{
			get
			{
				if (пул == null)
				{
					пул =
					new Конкурентный_Пул<RandomNumberGenerator>();
				}




				return
				пул;
			}
		}




		/// <summary>
		/// Выдаёт RandomNumberGenerator - берёт из пула или создаёт новый
		/// </summary>
		private
		static
		RandomNumberGenerator
		Получить_Генератор()
		{
			// Берём Генератор из Пула,
			// если Пул пустой - создаём

			RandomNumberGenerator
			Генератор;




			if (Пул.Получить(out Генератор) == false)
			{
				Генератор =
				RandomNumberGenerator.Create();
			}




			return
			Генератор;
		}




		/// <summary>
		/// Возвращает генератор в пул
		/// </summary>
		private
		static
		void
		Вернуть_Генератор(RandomNumberGenerator Генератор)
		{
			Пул.Вернуть(Генератор);
		}




		/// <summary>
		/// Заполняет область Буфера криптографически сильными случайными числами
		/// </summary>
		/// 
		/// <param name="Буфер">Буфер, в котором нужно заполнить область</param>
		/// <param name="Смещение">Смещение в Буфере, с которого начинается область</param>
		/// <param name="Длина">Длина области в байтах</param>
		public
		static
		void
		Получить_Байты
		(
			byte[] Буфер,
			int Смещение,
			int Длина
		)
		{
			var
			Генератор =
			Получить_Генератор();




			Генератор.GetBytes(Буфер, Смещение, Длина);




			Вернуть_Генератор(Генератор);
		}




		/// <summary>
		/// Заполняет Буфер криптографически сильными случайными числами
		/// </summary>
		/// 
		/// <param name="Буфер">Буфер, который нужно заполнить</param>
		public
		static
		void
		Получить_Байты(byte[] Буфер)
		{
			var
			Генератор =
			Получить_Генератор();




			Генератор.GetBytes(Буфер);




			Вернуть_Генератор(Генератор);
		}




		/// <summary>
		/// Заполняет Буферы криптографически сильными случайными числами
		/// </summary>
		/// 
		/// <param name="Буферы">Буферы, которые нужно заполнить</param>
		public
		static
		void
		Получить_Байты(params byte[][] Буферы)
		{
			var
			Генератор =
			Получить_Генератор();




			foreach (byte[] Буфер in Буферы)
			{
				Генератор.GetBytes(Буфер);
			}




			Вернуть_Генератор(Генератор);
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение double в диапазоне 0...1
		/// </summary>
		public
		static
		double
		Получить_Double()
		{
			byte[]
			Буфер =
			new byte[sizeof(UInt64)];




			var
			Генератор =
			Получить_Генератор();




			Генератор.GetBytes(Буфер);




			Вернуть_Генератор(Генератор);




			UInt64
			Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(UInt64 *)Указатель_На_Буфер;
				}
			}




			const
			double
			Основание =
			(double)(UInt64)0xFFFFFFFFFFFFFFFF;




			return
			(double)Число / Основание;
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение float в диапазоне 0...1
		/// </summary>
		public
		static
		float
		Получить_Float()
		{
			byte[]
			Буфер =
			new byte[sizeof(UInt32)];




			var
			Генератор =
			Получить_Генератор();




			Генератор.GetBytes(Буфер);




			Вернуть_Генератор(Генератор);




			UInt32
			Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(UInt32 *)Указатель_На_Буфер;
				}
			}




			const
			float
			Основание =
			(float)(UInt32)0xFFFFFFFF;




			return
			(float)Число / Основание;
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение UInt64
		/// </summary>
		public
		static
		UInt64
		Получить_UInt64()
		{
			byte[]
			Буфер =
			new byte[sizeof(UInt64)];




			var
			Генератор =
			Получить_Генератор();




			Генератор.GetBytes(Буфер);




			Вернуть_Генератор(Генератор);




			UInt64
			Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(UInt64 *)Указатель_На_Буфер;
				}
			}




			return
			Число;
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение Int64
		/// </summary>
		public
		static
		Int64
		Получить_Int64()
		{
			byte[]
			Буфер =
			new byte[sizeof(Int64)];




			var
			Генератор =
			Получить_Генератор();




			Генератор.GetBytes(Буфер);




			Вернуть_Генератор(Генератор);




			Int64
			Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(Int64 *)Указатель_На_Буфер;
				}
			}




			return
			Число;
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение UInt32
		/// </summary>
		public
		static
		UInt32
		Получить_UInt32()
		{
			byte[]
			Буфер =
			new byte[sizeof(UInt32)];




			var
			Генератор =
			Получить_Генератор();




			Генератор.GetBytes(Буфер);




			Вернуть_Генератор(Генератор);




			UInt32
			Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(UInt32 *)Указатель_На_Буфер;
				}
			}




			return
			Число;
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение Int32
		/// </summary>
		public
		static
		Int32
		Получить_Int32()
		{
			byte[]
			Буфер =
			new byte[sizeof(Int32)];




			var
			Генератор =
			Получить_Генератор();




			Генератор.GetBytes(Буфер);




			Вернуть_Генератор(Генератор);




			Int32
			Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(Int32 *)Указатель_На_Буфер;
				}
			}




			return
			Число;
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение UInt16
		/// </summary>
		public
		static
		UInt16
		Получить_UInt16()
		{
			byte[]
			Буфер =
			new byte[sizeof(UInt16)];




			var
			Генератор =
			Получить_Генератор();




			Генератор.GetBytes(Буфер);




			Вернуть_Генератор(Генератор);




			UInt16
			Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(UInt16 *)Указатель_На_Буфер;
				}
			}




			return
			Число;
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение Int16
		/// </summary>
		public
		static
		Int16
		Получить_Int16()
		{
			byte[]
			Буфер =
			new byte[sizeof(Int16)];




			var
			Генератор =
			Получить_Генератор();




			Генератор.GetBytes(Буфер);




			Вернуть_Генератор(Генератор);




			Int16
			Число;

			unsafe
			{
				fixed (byte * Указатель_На_Буфер = Буфер)
				{
					Число = *(Int16 *)Указатель_На_Буфер;
				}
			}




			return
			Число;
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение Byte
		/// </summary>
		public
		static
		Byte
		Получить_Byte()
		{
			byte[]
			Буфер =
			new byte[sizeof(Byte)];




			var
			Генератор =
			Получить_Генератор();




			Генератор.GetBytes(Буфер);




			Вернуть_Генератор(Генератор);




			return
			Буфер[0];
		}




		/// <summary>
		/// Возвращает криптографически сильное случайное значение SByte
		/// </summary>
		public
		static
		SByte
		Получить_SByte()
		{
			byte[]
			Буфер =
			new byte[sizeof(SByte)];




			var
			Генератор =
			Получить_Генератор();




			Генератор.GetBytes(Буфер);




			Вернуть_Генератор(Генератор);




			return
			(SByte)Буфер[0];
		}
	}
}
