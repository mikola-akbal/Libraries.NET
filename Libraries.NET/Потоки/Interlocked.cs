namespace
Потоки
{
	public
	static
	class
	Interlocked
	{
		/// <summary>
		/// Если Location > Comparand, помещает Value в Location.
		/// Возвращает изначальное значение Location.
		/// </summary>
		public
		static
		int
		CompareExchangeGreater(ref int Location, int Value, int Comparand)
		{
			/* Цикл с небольшим количеством итераций
			 * 
			 * В тех случаях, когда условие не выполняется,
			 * или нет конфликта с другим потоком, итерация всего одна
			*/
			CycleBegin:

			// Берём локальную копию Location
			int Local = Location;

			/* Сравниваем по условию
			 * Если условие выполняется - пробуем выполнить замену
			*/
			if (Local > Comparand)
			{
				/* Выполняем замену только в том случае, если Location совпадает с Local,
				 * т.е. за время копирования Location в локальную переменную и
				 * проверки условия Location не изменилась
				 * 
				 * В Original попадает значение Location на момент этой атомарной операции
				*/
				int Original = System.Threading.Interlocked.CompareExchange(ref Location, Value, Local);

				// Если Original совпадает с Local - операция замены успешно осуществлена
				if (Original == Local)
				{
					// Возвращаем изначальное значение
					return Original;
				}

				/* Original != Local
				 * 
				 * Если не совпадает - Location была изменена другим потоком и
				 * операция замены не осуществилась по причине неравенства Location и Local
				 * 
				 * В этом случае запускаем дополнительную итерацию
				*/
				goto CycleBegin;
			}

			/* Условие не выполняется
			 * Просто возвращаем изначальное значение
			*/
			return Local;
		}




		/// <summary>
		/// Если Location > Comparand, помещает Value в Location.
		/// Возвращает изначальное значение Location.
		/// </summary>
		public
		static
		Int64
		CompareExchangeGreater(ref Int64 Location, Int64 Value, Int64 Comparand)
		{
			/* Цикл с небольшим количеством итераций
			 * 
			 * В тех случаях, когда условие не выполняется,
			 * или нет конфликта с другим потоком, итерация всего одна
			*/
			CycleBegin:

			// Берём локальную копию Location
			Int64 Local = Location;

			/* Сравниваем по условию
			 * Если условие выполняется - пробуем выполнить замену
			*/
			if (Local > Comparand)
			{
				/* Выполняем замену только в том случае, если Location совпадает с Local,
				 * т.е. за время копирования Location в локальную переменную и
				 * проверки условия Location не изменилась
				 * 
				 * В Original попадает значение Location на момент этой атомарной операции
				*/
				Int64 Original = System.Threading.Interlocked.CompareExchange(ref Location, Value, Local);

				// Если Original совпадает с Local - операция замены успешно осуществлена
				if (Original == Local)
				{
					// Возвращаем изначальное значение
					return Original;
				}

				/* Original != Local
				 * 
				 * Если не совпадает - Location была изменена другим потоком и
				 * операция замены не осуществилась по причине неравенства Location и Local
				 * 
				 * В этом случае запускаем дополнительную итерацию
				*/
				goto CycleBegin;
			}

			/* Условие не выполняется
			 * Просто возвращаем изначальное значение
			*/
			return Local;
		}




		/// <summary>
		/// Если Location > Comparand, помещает Value в Location.
		/// Возвращает изначальное значение Location.
		/// </summary>
		public
		static
		float
		CompareExchangeGreater(ref float Location, float Value, float Comparand)
		{
			/* Цикл с небольшим количеством итераций
			 * 
			 * В тех случаях, когда условие не выполняется,
			 * или нет конфликта с другим потоком, итерация всего одна
			*/
			CycleBegin:

			// Берём локальную копию Location
			float Local = Location;

			/* Сравниваем по условию
			 * Если условие выполняется - пробуем выполнить замену
			*/
			if (Local > Comparand)
			{
				/* Выполняем замену только в том случае, если Location совпадает с Local,
				 * т.е. за время копирования Location в локальную переменную и
				 * проверки условия Location не изменилась
				 * 
				 * В Original попадает значение Location на момент этой атомарной операции
				*/
				float Original = System.Threading.Interlocked.CompareExchange(ref Location, Value, Local);

				// Если Original совпадает с Local - операция замены успешно осуществлена
				if (Original == Local)
				{
					// Возвращаем изначальное значение
					return Original;
				}

				/* Original != Local
				 * 
				 * Если не совпадает - Location была изменена другим потоком и
				 * операция замены не осуществилась по причине неравенства Location и Local
				 * 
				 * В этом случае запускаем дополнительную итерацию
				*/
				goto CycleBegin;
			}

			/* Условие не выполняется
			 * Просто возвращаем изначальное значение
			*/
			return Local;
		}




		/// <summary>
		/// Если Location > Comparand, помещает Value в Location.
		/// Возвращает изначальное значение Location.
		/// </summary>
		public static double CompareExchangeGreater(ref double Location, double Value, double Comparand)
		{
			/* Цикл с небольшим количеством итераций
			 * 
			 * В тех случаях, когда условие не выполняется,
			 * или нет конфликта с другим потоком, итерация всего одна
			*/
			CycleBegin:

			// Берём локальную копию Location
			double Local = Location;

			/* Сравниваем по условию
			 * Если условие выполняется - пробуем выполнить замену
			*/
			if (Local > Comparand)
			{
				/* Выполняем замену только в том случае, если Location совпадает с Local,
				 * т.е. за время копирования Location в локальную переменную и
				 * проверки условия Location не изменилась
				 * 
				 * В Original попадает значение Location на момент этой атомарной операции
				*/
				double Original = System.Threading.Interlocked.CompareExchange(ref Location, Value, Local);

				// Если Original совпадает с Local - операция замены успешно осуществлена
				if (Original == Local)
				{
					// Возвращаем изначальное значение
					return Original;
				}

				/* Original != Local
				 * 
				 * Если не совпадает - Location была изменена другим потоком и
				 * операция замены не осуществилась по причине неравенства Location и Local
				 * 
				 * В этом случае запускаем дополнительную итерацию
				*/
				goto CycleBegin;
			}

			/* Условие не выполняется
			 * Просто возвращаем изначальное значение
			*/
			return Local;
		}

		/// <summary>
		/// Если Location < Comparand, помещает Value в Location.
		/// Возвращает изначальное значение Location.
		/// </summary>
		public static int CompareExchangeLess(ref int Location, int Value, int Comparand)
		{
			/* Цикл с небольшим количеством итераций
			 * 
			 * В тех случаях, когда условие не выполняется,
			 * или нет конфликта с другим потоком, итерация всего одна
			*/
			CycleBegin:

			// Берём локальную копию Location
			int Local = Location;

			/* Сравниваем по условию
			 * Если условие выполняется - пробуем выполнить замену
			*/
			if (Local < Comparand)
			{
				/* Выполняем замену только в том случае, если Location совпадает с Local,
				 * т.е. за время копирования Location в локальную переменную и
				 * проверки условия Location не изменилась
				 * 
				 * В Original попадает значение Location на момент этой атомарной операции
				*/
				int Original = System.Threading.Interlocked.CompareExchange(ref Location, Value, Local);

				// Если Original совпадает с Local - операция замены успешно осуществлена
				if (Original == Local)
				{
					// Возвращаем изначальное значение
					return Original;
				}

				/* Original != Local
				 * 
				 * Если не совпадает - Location была изменена другим потоком и
				 * операция замены не осуществилась по причине неравенства Location и Local
				 * 
				 * В этом случае запускаем дополнительную итерацию
				*/
				goto CycleBegin;
			}

			/* Условие не выполняется
			 * Просто возвращаем изначальное значение
			*/
			return Local;
		}

		/// <summary>
		/// Если Location < Comparand, помещает Value в Location.
		/// Возвращает изначальное значение Location.
		/// </summary>
		public static Int64 CompareExchangeLess(ref Int64 Location, Int64 Value, Int64 Comparand)
		{
			/* Цикл с небольшим количеством итераций
			 * 
			 * В тех случаях, когда условие не выполняется,
			 * или нет конфликта с другим потоком, итерация всего одна
			*/
			CycleBegin:

			// Берём локальную копию Location
			Int64 Local = Location;

			/* Сравниваем по условию
			 * Если условие выполняется - пробуем выполнить замену
			*/
			if (Local < Comparand)
			{
				/* Выполняем замену только в том случае, если Location совпадает с Local,
				 * т.е. за время копирования Location в локальную переменную и
				 * проверки условия Location не изменилась
				 * 
				 * В Original попадает значение Location на момент этой атомарной операции
				*/
				Int64 Original = System.Threading.Interlocked.CompareExchange(ref Location, Value, Local);

				// Если Original совпадает с Local - операция замены успешно осуществлена
				if (Original == Local)
				{
					// Возвращаем изначальное значение
					return Original;
				}

				/* Original != Local
				 * 
				 * Если не совпадает - Location была изменена другим потоком и
				 * операция замены не осуществилась по причине неравенства Location и Local
				 * 
				 * В этом случае запускаем дополнительную итерацию
				*/
				goto CycleBegin;
			}

			/* Условие не выполняется
			 * Просто возвращаем изначальное значение
			*/
			return Local;
		}

		/// <summary>
		/// Если Location < Comparand, помещает Value в Location.
		/// Возвращает изначальное значение Location.
		/// </summary>
		public static float CompareExchangeLess(ref float Location, float Value, float Comparand)
		{
			/* Цикл с небольшим количеством итераций
			 * 
			 * В тех случаях, когда условие не выполняется,
			 * или нет конфликта с другим потоком, итерация всего одна
			*/
			CycleBegin:

			// Берём локальную копию Location
			float Local = Location;

			/* Сравниваем по условию
			 * Если условие выполняется - пробуем выполнить замену
			*/
			if (Local < Comparand)
			{
				/* Выполняем замену только в том случае, если Location совпадает с Local,
				 * т.е. за время копирования Location в локальную переменную и
				 * проверки условия Location не изменилась
				 * 
				 * В Original попадает значение Location на момент этой атомарной операции
				*/
				float Original = System.Threading.Interlocked.CompareExchange(ref Location, Value, Local);

				// Если Original совпадает с Local - операция замены успешно осуществлена
				if (Original == Local)
				{
					// Возвращаем изначальное значение
					return Original;
				}

				/* Original != Local
				 * 
				 * Если не совпадает - Location была изменена другим потоком и
				 * операция замены не осуществилась по причине неравенства Location и Local
				 * 
				 * В этом случае запускаем дополнительную итерацию
				*/
				goto CycleBegin;
			}

			/* Условие не выполняется
			 * Просто возвращаем изначальное значение
			*/
			return Local;
		}

		/// <summary>
		/// Если Location < Comparand, помещает Value в Location.
		/// Возвращает изначальное значение Location.
		/// </summary>
		public static double CompareExchangeLess(ref double Location, double Value, double Comparand)
		{
			/* Цикл с небольшим количеством итераций
			 * 
			 * В тех случаях, когда условие не выполняется,
			 * или нет конфликта с другим потоком, итерация всего одна
			*/
			CycleBegin:

			// Берём локальную копию Location
			double Local = Location;

			/* Сравниваем по условию
			 * Если условие выполняется - пробуем выполнить замену
			*/
			if (Local < Comparand)
			{
				/* Выполняем замену только в том случае, если Location совпадает с Local,
				 * т.е. за время копирования Location в локальную переменную и
				 * проверки условия Location не изменилась
				 * 
				 * В Original попадает значение Location на момент этой атомарной операции
				*/
				double Original = System.Threading.Interlocked.CompareExchange(ref Location, Value, Local);

				// Если Original совпадает с Local - операция замены успешно осуществлена
				if (Original == Local)
				{
					// Возвращаем изначальное значение
					return Original;
				}

				/* Original != Local
				 * 
				 * Если не совпадает - Location была изменена другим потоком и
				 * операция замены не осуществилась по причине неравенства Location и Local
				 * 
				 * В этом случае запускаем дополнительную итерацию
				*/
				goto CycleBegin;
			}

			/* Условие не выполняется
			 * Просто возвращаем изначальное значение
			*/
			return Local;
		}

		/// <summary>
		/// Если Location >= Comparand, помещает Value в Location.
		/// Возвращает изначальное значение Location.
		/// </summary>
		public static int CompareExchangeGreaterOrEqual(ref int Location, int Value, int Comparand)
		{
			/* Цикл с небольшим количеством итераций
			 * 
			 * В тех случаях, когда условие не выполняется,
			 * или нет конфликта с другим потоком, итерация всего одна
			*/
			CycleBegin:

			// Берём локальную копию Location
			int Local = Location;

			/* Сравниваем по условию
			 * Если условие выполняется - пробуем выполнить замену
			*/
			if (Local >= Comparand)
			{
				/* Выполняем замену только в том случае, если Location совпадает с Local,
				 * т.е. за время копирования Location в локальную переменную и
				 * проверки условия Location не изменилась
				 * 
				 * В Original попадает значение Location на момент этой атомарной операции
				*/
				int Original = System.Threading.Interlocked.CompareExchange(ref Location, Value, Local);

				// Если Original совпадает с Local - операция замены успешно осуществлена
				if (Original == Local)
				{
					// Возвращаем изначальное значение
					return Original;
				}

				/* Original != Local
				 * 
				 * Если не совпадает - Location была изменена другим потоком и
				 * операция замены не осуществилась по причине неравенства Location и Local
				 * 
				 * В этом случае запускаем дополнительную итерацию
				*/
				goto CycleBegin;
			}

			/* Условие не выполняется
			 * Просто возвращаем изначальное значение
			*/
			return Local;
		}

		/// <summary>
		/// Если Location >= Comparand, помещает Value в Location.
		/// Возвращает изначальное значение Location.
		/// </summary>
		public static Int64 CompareExchangeGreaterOrEqual(ref Int64 Location, Int64 Value, Int64 Comparand)
		{
			/* Цикл с небольшим количеством итераций
			 * 
			 * В тех случаях, когда условие не выполняется,
			 * или нет конфликта с другим потоком, итерация всего одна
			*/
			CycleBegin:

			// Берём локальную копию Location
			Int64 Local = Location;

			/* Сравниваем по условию
			 * Если условие выполняется - пробуем выполнить замену
			*/
			if (Local >= Comparand)
			{
				/* Выполняем замену только в том случае, если Location совпадает с Local,
				 * т.е. за время копирования Location в локальную переменную и
				 * проверки условия Location не изменилась
				 * 
				 * В Original попадает значение Location на момент этой атомарной операции
				*/
				Int64 Original = System.Threading.Interlocked.CompareExchange(ref Location, Value, Local);

				// Если Original совпадает с Local - операция замены успешно осуществлена
				if (Original == Local)
				{
					// Возвращаем изначальное значение
					return Original;
				}

				/* Original != Local
				 * 
				 * Если не совпадает - Location была изменена другим потоком и
				 * операция замены не осуществилась по причине неравенства Location и Local
				 * 
				 * В этом случае запускаем дополнительную итерацию
				*/
				goto CycleBegin;
			}

			/* Условие не выполняется
			 * Просто возвращаем изначальное значение
			*/
			return Local;
		}

		/// <summary>
		/// Если Location >= Comparand, помещает Value в Location.
		/// Возвращает изначальное значение Location.
		/// </summary>
		public static float CompareExchangeGreaterOrEqual(ref float Location, float Value, float Comparand)
		{
			/* Цикл с небольшим количеством итераций
			 * 
			 * В тех случаях, когда условие не выполняется,
			 * или нет конфликта с другим потоком, итерация всего одна
			*/
			CycleBegin:

			// Берём локальную копию Location
			float Local = Location;

			/* Сравниваем по условию
			 * Если условие выполняется - пробуем выполнить замену
			*/
			if (Local >= Comparand)
			{
				/* Выполняем замену только в том случае, если Location совпадает с Local,
				 * т.е. за время копирования Location в локальную переменную и
				 * проверки условия Location не изменилась
				 * 
				 * В Original попадает значение Location на момент этой атомарной операции
				*/
				float Original = System.Threading.Interlocked.CompareExchange(ref Location, Value, Local);

				// Если Original совпадает с Local - операция замены успешно осуществлена
				if (Original == Local)
				{
					// Возвращаем изначальное значение
					return Original;
				}

				/* Original != Local
				 * 
				 * Если не совпадает - Location была изменена другим потоком и
				 * операция замены не осуществилась по причине неравенства Location и Local
				 * 
				 * В этом случае запускаем дополнительную итерацию
				*/
				goto CycleBegin;
			}

			/* Условие не выполняется
			 * Просто возвращаем изначальное значение
			*/
			return Local;
		}

		/// <summary>
		/// Если Location >= Comparand, помещает Value в Location.
		/// Возвращает изначальное значение Location.
		/// </summary>
		public static double CompareExchangeGreaterOrEqual(ref double Location, double Value, double Comparand)
		{
			/* Цикл с небольшим количеством итераций
			 * 
			 * В тех случаях, когда условие не выполняется,
			 * или нет конфликта с другим потоком, итерация всего одна
			*/
			CycleBegin:

			// Берём локальную копию Location
			double Local = Location;

			/* Сравниваем по условию
			 * Если условие выполняется - пробуем выполнить замену
			*/
			if (Local >= Comparand)
			{
				/* Выполняем замену только в том случае, если Location совпадает с Local,
				 * т.е. за время копирования Location в локальную переменную и
				 * проверки условия Location не изменилась
				 * 
				 * В Original попадает значение Location на момент этой атомарной операции
				*/
				double Original = System.Threading.Interlocked.CompareExchange(ref Location, Value, Local);

				// Если Original совпадает с Local - операция замены успешно осуществлена
				if (Original == Local)
				{
					// Возвращаем изначальное значение
					return Original;
				}

				/* Original != Local
				 * 
				 * Если не совпадает - Location была изменена другим потоком и
				 * операция замены не осуществилась по причине неравенства Location и Local
				 * 
				 * В этом случае запускаем дополнительную итерацию
				*/
				goto CycleBegin;
			}

			/* Условие не выполняется
			 * Просто возвращаем изначальное значение
			*/
			return Local;
		}

		/// <summary>
		/// Если Location <= Comparand, помещает Value в Location.
		/// Возвращает изначальное значение Location.
		/// </summary>
		public static int CompareExchangeLessOrEqual(ref int Location, int Value, int Comparand)
		{
			/* Цикл с небольшим количеством итераций
			 * 
			 * В тех случаях, когда условие не выполняется,
			 * или нет конфликта с другим потоком, итерация всего одна
			*/
			CycleBegin:

			// Берём локальную копию Location
			int Local = Location;

			/* Сравниваем по условию
			 * Если условие выполняется - пробуем выполнить замену
			*/
			if (Local <= Comparand)
			{
				/* Выполняем замену только в том случае, если Location совпадает с Local,
				 * т.е. за время копирования Location в локальную переменную и
				 * проверки условия Location не изменилась
				 * 
				 * В Original попадает значение Location на момент этой атомарной операции
				*/
				int Original = System.Threading.Interlocked.CompareExchange(ref Location, Value, Local);

				// Если Original совпадает с Local - операция замены успешно осуществлена
				if (Original == Local)
				{
					// Возвращаем изначальное значение
					return Original;
				}

				/* Original != Local
				 * 
				 * Если не совпадает - Location была изменена другим потоком и
				 * операция замены не осуществилась по причине неравенства Location и Local
				 * 
				 * В этом случае запускаем дополнительную итерацию
				*/
				goto CycleBegin;
			}

			/* Условие не выполняется
			 * Просто возвращаем изначальное значение
			*/
			return Local;
		}

		/// <summary>
		/// Если Location <= Comparand, помещает Value в Location.
		/// Возвращает изначальное значение Location.
		/// </summary>
		public static Int64 CompareExchangeLessOrEqual(ref Int64 Location, Int64 Value, Int64 Comparand)
		{
			/* Цикл с небольшим количеством итераций
			 * 
			 * В тех случаях, когда условие не выполняется,
			 * или нет конфликта с другим потоком, итерация всего одна
			*/
			CycleBegin:

			// Берём локальную копию Location
			Int64 Local = Location;

			/* Сравниваем по условию
			 * Если условие выполняется - пробуем выполнить замену
			*/
			if (Local <= Comparand)
			{
				/* Выполняем замену только в том случае, если Location совпадает с Local,
				 * т.е. за время копирования Location в локальную переменную и
				 * проверки условия Location не изменилась
				 * 
				 * В Original попадает значение Location на момент этой атомарной операции
				*/
				Int64 Original = System.Threading.Interlocked.CompareExchange(ref Location, Value, Local);

				// Если Original совпадает с Local - операция замены успешно осуществлена
				if (Original == Local)
				{
					// Возвращаем изначальное значение
					return Original;
				}

				/* Original != Local
				 * 
				 * Если не совпадает - Location была изменена другим потоком и
				 * операция замены не осуществилась по причине неравенства Location и Local
				 * 
				 * В этом случае запускаем дополнительную итерацию
				*/
				goto CycleBegin;
			}

			/* Условие не выполняется
			 * Просто возвращаем изначальное значение
			*/
			return Local;
		}

		/// <summary>
		/// Если Location <= Comparand, помещает Value в Location.
		/// Возвращает изначальное значение Location.
		/// </summary>
		public static float CompareExchangeLessOrEqual(ref float Location, float Value, float Comparand)
		{
			/* Цикл с небольшим количеством итераций
			 * 
			 * В тех случаях, когда условие не выполняется,
			 * или нет конфликта с другим потоком, итерация всего одна
			*/
			CycleBegin:

			// Берём локальную копию Location
			float Local = Location;

			/* Сравниваем по условию
			 * Если условие выполняется - пробуем выполнить замену
			*/
			if (Local <= Comparand)
			{
				/* Выполняем замену только в том случае, если Location совпадает с Local,
				 * т.е. за время копирования Location в локальную переменную и
				 * проверки условия Location не изменилась
				 * 
				 * В Original попадает значение Location на момент этой атомарной операции
				*/
				float Original = System.Threading.Interlocked.CompareExchange(ref Location, Value, Local);

				// Если Original совпадает с Local - операция замены успешно осуществлена
				if (Original == Local)
				{
					// Возвращаем изначальное значение
					return Original;
				}

				/* Original != Local
				 * 
				 * Если не совпадает - Location была изменена другим потоком и
				 * операция замены не осуществилась по причине неравенства Location и Local
				 * 
				 * В этом случае запускаем дополнительную итерацию
				*/
				goto CycleBegin;
			}

			/* Условие не выполняется
			 * Просто возвращаем изначальное значение
			*/
			return Local;
		}

		/// <summary>
		/// Если Location <= Comparand, помещает Value в Location.
		/// Возвращает изначальное значение Location.
		/// </summary>
		public static double CompareExchangeLessOrEqual(ref double Location, double Value, double Comparand)
		{
			/* Цикл с небольшим количеством итераций
			 * 
			 * В тех случаях, когда условие не выполняется,
			 * или нет конфликта с другим потоком, итерация всего одна
			*/
			CycleBegin:

			// Берём локальную копию Location
			double Local = Location;

			/* Сравниваем по условию
			 * Если условие выполняется - пробуем выполнить замену
			*/
			if (Local <= Comparand)
			{
				/* Выполняем замену только в том случае, если Location совпадает с Local,
				 * т.е. за время копирования Location в локальную переменную и
				 * проверки условия Location не изменилась
				 * 
				 * В Original попадает значение Location на момент этой атомарной операции
				*/
				double Original = System.Threading.Interlocked.CompareExchange(ref Location, Value, Local);

				// Если Original совпадает с Local - операция замены успешно осуществлена
				if (Original == Local)
				{
					// Возвращаем изначальное значение
					return Original;
				}

				/* Original != Local
				 * 
				 * Если не совпадает - Location была изменена другим потоком и
				 * операция замены не осуществилась по причине неравенства Location и Local
				 * 
				 * В этом случае запускаем дополнительную итерацию
				*/
				goto CycleBegin;
			}

			/* Условие не выполняется
			 * Просто возвращаем изначальное значение
			*/
			return Local;
		}
	}
}
