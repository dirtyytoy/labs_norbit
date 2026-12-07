using Norbit.Study.Kgu.PracticeApp.Entities;
using Norbit.Study.Kgu.PracticeLib.Sorting;

namespace Norbit.Study.Kgu.PracticeApp.Lessons;

/// <summary>
/// Задания темы "Делегаты, события, лямбда-выражения".
/// </summary>
internal static class DelegatesLesson
{
	/// <summary>
	/// Собственный тип делегата для оповещений о посылке.
	/// </summary>
	/// <param name="message">Текст оповещения.</param>
	private delegate void ParcelNotifier(string message);

	/// <summary>
	/// Сортирует массивы разных типов одним методом, меняя только делегат сравнения.
	/// </summary>
	public static void ShowDelegateSort()
	{
		var numbers = new[] { 42, 7, -3, 19, 0, 7, 100 };

		ArraySorter.SortItems(numbers, CompareAscending);
		Console.WriteLine($"Числа по возрастанию (метод): {string.Join(" ", numbers)}");

		ArraySorter.SortItems(numbers, delegate (int left, int right) { return right.CompareTo(left); });
		Console.WriteLine($"Числа по убыванию (анонимный метод): {string.Join(" ", numbers)}");

		var words = new[] { "посылка", "дрон", "курьер", "склад", "трек-номер" };
		ArraySorter.SortItems(words, (left, right) => left.Length.CompareTo(right.Length));
		Console.WriteLine($"Слова по длине (лямбда): {string.Join(" ", words)}");

		var parcels = ParcelCatalog.Create().ToArray();
		ItemComparison<Parcel> byWeight = (left, right) => left.Weight.CompareTo(right.Weight);
		ArraySorter.SortItems(parcels, byWeight);
		Console.WriteLine("Посылки по весу (делегат в переменной):");

		foreach (var parcel in parcels)
		{
			Console.WriteLine($"  {parcel}");
		}
	}

	/// <summary>
	/// Подписывается на события сортировщика, затем отписывается.
	/// </summary>
	public static void ShowSortEvents()
	{
		var sorter = new ArraySorter();
		sorter.SortStarted += OnSortStarted;
		sorter.SortCompleted += OnSortCompleted;
		sorter.SortCompleted += (sender, e) => Console.WriteLine($"  второй подписчик: сравнений на элемент {(double)e.ComparisonCount / e.ItemCount:F1}");

		var students = new[]
		{
			new Student("Смирнова Анна", "21-ИС-014"),
			new Student("Белов Игорь", "21-ИС-003"),
			new Student("Орлова Мария", "21-ИС-027")
		};

		sorter.Sort(students, (left, right) => string.CompareOrdinal(left.RecordBookNumber, right.RecordBookNumber));
		Console.WriteLine($"Студенты по зачётке: {string.Join("; ", students.Select(student => student.ToString()))}");

		sorter.SortStarted -= OnSortStarted;
		sorter.SortCompleted -= OnSortCompleted;
		Console.WriteLine("Первые обработчики отписаны, остался только лямбда-подписчик:");
		sorter.Sort(new[] { 3.5, 1.25, 2.0 }, (left, right) => left.CompareTo(right));
	}

	/// <summary>
	/// Свой тип делегата, многоадресный вызов, Func, Action, Predicate и замыкания.
	/// </summary>
	public static void ShowDelegateTypes()
	{
		var deliveredCount = 0;

		ParcelNotifier notifier = message => Console.WriteLine($"  SMS: {message}");
		notifier += message => Console.WriteLine($"  E-mail: {message}");
		notifier += message => deliveredCount++;

		Console.WriteLine($"В делегате {notifier.GetInvocationList().Length} метода, вызываем все сразу:");
		notifier("посылка 123 доставлена");
		notifier.Invoke("посылка 124 доставлена");
		Console.WriteLine($"Замыкание посчитало оповещения: {deliveredCount}");

		Func<double, double, double> cost = (weight, distance) => (weight * 25) + (distance * 12);
		Action<string> print = text => Console.WriteLine($"  > {text}");
		Predicate<Parcel> isHeavy = parcel => parcel.Weight > 10;
		Func<int, Func<int, int>> makeAdder = step => value => value + step;

		print($"Func: 2 кг на 10 км стоят {cost(2, 10)} руб.");
		print($"Predicate: тяжёлых посылок {ParcelCatalog.Create().FindAll(isHeavy).Count}");
		print($"Лямбда, возвращающая лямбду: 5 + 3 = {makeAdder(3)(5)}");

		var actions = new List<Action>();

		for (var i = 1; i <= 3; i++)
		{
			var copy = i;
			actions.Add(() => Console.Write($"{copy} "));
		}

		Console.Write("Каждая лямбда помнит своё значение: ");
		actions.ForEach(action => action());
		Console.WriteLine();
	}

	/// <summary>
	/// Сравнение чисел по возрастанию для передачи как группа методов.
	/// </summary>
	/// <param name="left">Первое число.</param>
	/// <param name="right">Второе число.</param>
	/// <returns>Результат сравнения.</returns>
	private static int CompareAscending(int left, int right)
	{
		return left.CompareTo(right);
	}

	/// <summary>
	/// Обработчик события без данных.
	/// </summary>
	/// <param name="sender">Сортировщик.</param>
	/// <param name="e">Пустые данные.</param>
	private static void OnSortStarted(object? sender, EventArgs e)
	{
		Console.WriteLine("  событие: сортировка началась");
	}

	/// <summary>
	/// Обработчик события с данными.
	/// </summary>
	/// <param name="sender">Сортировщик.</param>
	/// <param name="e">Итоги сортировки.</param>
	private static void OnSortCompleted(object? sender, SortCompletedEventArgs e)
	{
		Console.WriteLine($"  событие: отсортировано {e.ItemCount} элементов, сравнений {e.ComparisonCount}");
	}
}
