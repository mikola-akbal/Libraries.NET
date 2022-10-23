using System;

namespace Утилиты
{
	public static partial class Расширение_ByteArray
	{
		/// <summary>
		/// Возвращает bool - равен ли Этот массив Сравниваемому численно
		/// </summary>
		/// 
		/// <remarks>
		/// Два массива равны численно, если имеют одинаковую длину и одинаковое содержание всех байтов
		/// </remarks>
		public static bool Равен_Численно(this byte[] Этот, byte[] Сравниваемый)
		{
			return Байтовый_Массив.Равны_Численно(Этот, Сравниваемый);
		}
	}
}
