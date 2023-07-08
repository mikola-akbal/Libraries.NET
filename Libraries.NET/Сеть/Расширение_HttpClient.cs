using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;




namespace Сеть
{
	/// <summary>
	/// Расширение класса HttpClient
	/// </summary>
	public
	static
	class
	Расширение_HttpClient
	{
		/// <summary>
		/// Отправляет HTTP Запрос с таймаутом и возвращает ответ
		/// </summary>
		/// 
		/// <remarks>
		/// В случае отсутствия заголовка User-Agent, добавляет его со значением .NET Framework HttpClient
		/// </remarks>
		/// 
		/// <param name="Http_Запрос">HTTP Запрос</param>
		/// <param name="Таймаут">Таймаут в миллисекундах или Timeout.Infinite</param>
		/// 
		/// <returns>
		/// HttpResponseMessage
		/// </returns>
		/// 
		/// <exception cref="TaskCanceledException">В случае таймаута</exception>
		/// <exception cref="HttpRequestException">Исключение при выполнении HTTP запроса - проблемы с сетью, DNS, сертификатом и т.п.</exception>
		public
		static
		async
		Task<HttpResponseMessage>
		Отправить_Async
		(
			this HttpClient HttpClient,
			HttpRequestMessage Http_Запрос,
			int Таймаут
		)
		{
			if (!Http_Запрос.Headers.Contains("User-Agent"))
			{
				Http_Запрос.Headers.Add("User-Agent", ".NET Framework HttpClient");
			}




			var CancellationTokenSource = new CancellationTokenSource();

			var CancellationToken = CancellationTokenSource.Token;

			// При таймауте выбрасывает TaskCanceledException
			CancellationTokenSource.CancelAfter(Таймаут);




			var
			Http_Ответ =
			await
			HttpClient.SendAsync(Http_Запрос, CancellationToken);




			return
			Http_Ответ;
		}
	}
}
