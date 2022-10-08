using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Сеть
{
	/// <summary>
	/// HTTP Клиент
	/// </summary>
	public static class Http_Клиент
	{
		/// <summary>
		/// Получает Ответ по указанному URL
		/// </summary>
		/// 
		/// <remarks>
		/// Использует метод GET
		/// </remarks>
		/// 
		/// <param name="URL">URL HTTP запроса</param>
		/// <param name="Таймаут">Таймаут в миллисекундах или Timeout.Infinite</param>
		/// 
		/// <returns>
		/// Байтовый Массив - Тело Ответа, может иметь нулевую длину
		/// </returns>
		public static async Task<byte[]> Получить_Async(string URL, int Таймаут)
		{
			var Http_Запрос = new HttpRequestMessage(HttpMethod.Get, URL);

			Http_Запрос.Headers.Add("Accept", "*/*");




			HttpResponseMessage Http_Ответ;

			using (var Http_Клиент = new HttpClient())
			{
				Http_Ответ = await Http_Клиент.Отправить_Async(Http_Запрос, Таймаут);
			}




			if (Http_Ответ == null)
			{
				throw new ArgumentNullException("Метод Http_Клиент.Отправить_Async() вернул null");
			}

			// Результат HTTP запроса НЕ успешный
			if (!Http_Ответ.IsSuccessStatusCode)
			{
				throw new ArgumentException($"НЕ успешный результат HTTP запроса: {Http_Ответ.StatusCode.ToString()}, {Http_Ответ.ReasonPhrase}");
			}




			byte[] Тело = await Http_Ответ.Content.ReadAsByteArrayAsync();

			if (Тело == null)
			{
				throw new ArgumentNullException("Метод Http_Ответ.Content.ReadAsByteArrayAsync() вернул null");
			}




			return Тело;
		}
	}
}
