using System;
using System.Threading;
using System.Threading.Tasks;
using Утилиты;

namespace Потоки
{
	/// <summary>
	/// Задача
	/// </summary>
	/// 
	/// <remarks>
	/// Базовый класс.
	/// Наследующие классы должны переопределять метод Задача_Async(), выполняющий полезную работу,
	/// кодом, использующим полезности базового класса и следующим соглашению о перезапуске в случае исключений.
	/// Смотри код Задача_Async() в базовом классе Задача.
	/// </remarks>
	public class Задача
	{
		/// <summary>
		/// Однопутный Семафор для методов запуска и остановки
		/// </summary>
		private readonly Однопутный_Семафор Однопутный_Семафор = new Однопутный_Семафор();




		/// <summary>
		/// Флаг, показывающий, что Задача запущена
		/// </summary>
		private bool Запущена = false;




		/// <summary>
		/// Источник Токена Завершения
		/// </summary>
		private CancellationTokenSource CancellationTokenSource;




		/// <summary>
		/// Токен Завершения
		/// </summary>
		protected CancellationToken CancellationToken
		{
			get
			{
				return CancellationTokenSource.Token;
			}
		}




		/// <summary>
		/// Сигнал Завершения
		/// </summary>
		protected bool Сигнал_Завершения
		{
			get
			{
				return CancellationTokenSource.IsCancellationRequested;
			}
		}




		/// <summary>
		/// Источник Завершения
		/// </summary>
		/// 
		/// <remarks>
		/// Этот Источник Завершения также завершаецца в качестве сигнала, что нужно завершить работу.
		/// Полезен для асинхронного ожидания сигнала завершения работы.
		/// </remarks>
		private TaskCompletionSource<bool> Источник_Завершения;




		/// <summary>
		/// Задача Завершения
		/// </summary>
		/// 
		/// <remarks>
		/// Задача, завершение которой являецца сигналом для завершения Задачи, выполняющей полезную работу
		/// </remarks>
		protected Task Задача_Завершения
		{
			get
			{
				return Источник_Завершения.Task;
			}
		}




		/// <summary>
		/// Флаг, показывающий трассировать ли процесс запуска и остановки Задачи
		/// </summary>
		protected bool Трассировка_Запуска_И_Остановки = true;




		/// <summary>
		/// Имя Задачи
		/// </summary>
		/// 
		/// <remarks>
		/// Отображаецца в трассировке
		/// </remarks>
		protected string Имя = null;




		/// <summary>
		/// Задача, выполняющая полезную работу
		/// </summary>
		/// 
		/// <remarks>
		/// Запускаецца методом запуска, а также, перезапускаецца пользовательским кодом
		/// </remarks>
		private Task Задача_;




		/// <summary>
		/// Задача, выполняющая полезную работу
		/// </summary>
		/// 
		/// <remarks>
		/// Производные классы переопределяют этот метод, реализуя полезную работу, используя полезности базового класса
		/// </remarks>
		protected virtual async Task Задача_Async()
		{
			try
			{
				while (true)
				{
					/* Некая полезная работа */

					await Сон_Async(Время_Сна: 60 * 60 * 1000);

					// Если установлен Сигнал Завершения - завершаем Задачу
					if (Сигнал_Завершения) return;
				}
			}

			// Отлавливаем все исключения - чтобы Задача не могла просто исчезнуть
			catch (Exception Исключение)
			{
				/* Если нужно - регистрируем Исключение */

				string Сообщение = $"Исключение: Тип = {Исключение.GetType().Name}, Сообщение = {Исключение.Message}";

				Отладка.Исключение(Сообщение, Исключение);

				if (Сигнал_Завершения) return;

				await Сон_Async(1000);

				if (Сигнал_Завершения) return;

				Перезапустить();
			}
		}




		/// <summary>
		/// Сон - либо указанной длительности, либо пробуждение по Задаче Завершения
		/// </summary>
		/// 
		/// <param name="Время_Сна">Время Сна в миллисекундах или Timeout.Infinite</param>
		protected async Task Сон_Async(int Время_Сна)
		{
			await Task.WhenAny(Task.Delay(Время_Сна), Задача_Завершения);
		}




		/// <summary>
		/// Ожидание завершения - либо указанной Задачи, либо пробуждение по Задаче Завершения
		/// </summary>
		protected async Task Ожидание_Async(Task Задача)
		{
			await Task.WhenAny(Задача, Задача_Завершения);
		}




		/// <summary>
		/// Перезапускает Задачу
		/// </summary>
		protected void Перезапустить()
		{
			// Перезапускаем Задачу
			Задача_ = Task.Run(Задача_Async);
		}




		/// <summary>
		/// Запускает Задачу
		/// </summary>
		public async Task Запустить_Async()
		{
			await Однопутный_Семафор.Занять_Async();

			try
			{
				if (Запущена)
				{
					return;
				}




				DateTime Начало = DateTime.Now;




				CancellationTokenSource = new CancellationTokenSource();

				Источник_Завершения = new TaskCompletionSource<bool>();

				Задача_ = Task.Run(Задача_Async);

				Запущена = true;
			}

			finally
			{
				Однопутный_Семафор.Освободить();
			}
		}




		/// <summary>
		/// Останавливает Задачу
		/// </summary>
		public async Task Остановить_Async()
		{
			await Однопутный_Семафор.Занять_Async();

			try
			{
				if (!Запущена)
				{
					return;
				}




				DateTime Начало = DateTime.Now;




				CancellationTokenSource.Cancel();

				// Завершаем Источник Завершения (являющийся сигналом завершения) -
				// это сигнал для завершения асинхронного ожидания на этом Источнике
				Источник_Завершения.SetResult(true);

				// Ожидаем завершение задачи
				await Задача_;

				Запущена = false;
			}

			finally
			{
				Однопутный_Семафор.Освободить();
			}
		}
	}
}
