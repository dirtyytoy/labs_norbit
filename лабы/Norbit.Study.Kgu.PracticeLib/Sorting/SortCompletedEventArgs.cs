namespace Norbit.Study.Kgu.PracticeLib.Sorting;

/// <summary>
/// Данные события об окончании сортировки.
/// </summary>
public class SortCompletedEventArgs : EventArgs
{
	/// <summary>
	/// Создаёт данные события.
	/// </summary>
	/// <param name="itemCount">Сколько элементов отсортировано.</param>
	/// <param name="comparisonCount">Сколько раз вызывалось сравнение.</param>
	/// <param name="elapsed">Время сортировки.</param>
	public SortCompletedEventArgs(int itemCount, int comparisonCount, TimeSpan elapsed)
	{
		ItemCount = itemCount;
		ComparisonCount = comparisonCount;
		Elapsed = elapsed;
	}

	/// <summary>
	/// Сколько элементов отсортировано.
	/// </summary>
	public int ItemCount { get; }

	/// <summary>
	/// Сколько раз вызывалось сравнение.
	/// </summary>
	public int ComparisonCount { get; }

	/// <summary>
	/// Время сортировки.
	/// </summary>
	public TimeSpan Elapsed { get; }
}
