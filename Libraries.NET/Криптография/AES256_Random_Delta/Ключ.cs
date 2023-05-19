using System;
using System.Security.Cryptography;




namespace Криптография
{
	public
	partial
	class
	AES256_Random_Delta
	{
		/// <summary>
		/// Устанавливает Ключ шифрования, 32 байта.
		/// Если равно null, сбрасывает ключ шифрования.
		/// </summary>
		public
		byte[]
		Ключ
		{
			set
			{
				// Если передан null - это сбрасывание ключа шифрования
				if (value == null)
				{
					// Устанавливаем в качестве ключа нулевой ключ
					Aes.Key = Нулевой_Ключ;

					// Возвращаем управление
					return;
				}

				// Если длина переданного ключа не равна 32 байтам - выбрасываем исключение
				if (value.Length != Длина_Ключа)
				{
					throw new ArgumentOutOfRangeException($"Длина Ключа должна быть равна {Длина_Ключа} байтам");
				}

				// Устанавливаем ключ шифрования
				Aes.Key = value;
			}
		}




		private
		static
		byte[]
		Поле_Нулевого_Ключа;

		/// <summary>
		/// Нулевой Ключ
		/// </summary>
		private
		static
		byte[]
		Нулевой_Ключ
		{
			get
			{
				if (Поле_Нулевого_Ключа == null)
				{
					Поле_Нулевого_Ключа = new byte[Длина_Ключа];
				}

				return Поле_Нулевого_Ключа;
			}
		}
	}
}
