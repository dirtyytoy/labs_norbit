using System.Diagnostics;

namespace Norbit.Study.Kgu.PracticeLib.Sorting;

/// <summary>
/// Сортировка вставками массива любого типа. Как сравнивать элементы, решает переданный делегат.
/// </summary>
public class ArraySorter
{
	/// <summary>
	/// Сортировка началась. Событие без данных.
	/// </summary>
	public event EventHandler? SortStarted;

	/// <summary>
	/// Сортировка закончилась. Событие с данными.
	/// </summary>
	public event EventHandler<SortCompletedEventArgs>? SortCompleted;

	/// <summary>
	/// Сортирует массив на месте и сообщает о начале и окончании событиями.
	/// </summary>
	/// <typeparam name="T">Тип элементов.</typeparam>
	/// <param name="items">Массив.</param>
	/// <param name="comparison">Сравнение двух элементов.</param>
	/// <exception cref="ArgumentNullException">Не передан массив или сравнение.</exception>
	public void Sort<T>(T[] items, ItemComparison<T> comparison)
	{
		ArgumentNullException.ThrowIfNull(items);
		ArgumentNullException.ThrowIfNull(comparison);

		SortStarted?.Invoke(this, EventArgs.Empty);

		var stopwatch = Stopwatch.StartNew();
		var comparisonCount = SortItems(items, comparison);

		SortCompleted?.Invoke(this, new SortCompletedEventArgs(items.Length, comparisonCount, stopwatch.Elapsed));
	}

	/// <summary>
	/// Сортирует массив на месте вставками. Порядок равных элементов сохраняется.
	/// </summary>
	/// <typeparam name="T">Тип элементов.</typeparam>
	/// <param name="items">Массив.</param>
	/// <param name="comparison">Сравнение двух элементов.</param>
	/// <returns>Сколько раз вызывалось сравнение.</returns>
	/// <exception cref="ArgumentNullException">Не передан массив или сравнение.</exception>
	public static int SortItems<T>(T[] items, ItemComparison<T> comparison)
	{
		ArgumentNullException.ThrowIfNull(items);
		ArgumentNullException.ThrowIfNull(comparison);

		var comparisonCount = 0;

		for (var i = 1; i < items.Length; i++)
		{
			var current = items[i];
			var j = i - 1;

			while (j >= 0)
			{
				comparisonCount++;

				if (comparison(items[j], current) <= 0)
				{
					break;
				}

				items[j + 1] = items[j];
				j--;
			}

			items[j + 1] = current;
		}

		return comparisonCount;
	}
}
