using System;

namespace Утилиты
{
	public static partial class Расширение_ByteArray
	{
		/// <summary>
		/// Возвращает bool - одинаковы ли Этот массив и Сравниваемый
		/// </summary>
		/// 
		/// <remarks>
		/// Два массива одинаковы, если имеют одинаковую длину и одинаковое содержание всех байтов
		/// </remarks>
		public static bool Одинаковый(this byte[] Этот, byte[] Сравниваемый)
		{
			return Байтовый_Массив.Одинаковы(Этот, Сравниваемый);
		}
	}
}
