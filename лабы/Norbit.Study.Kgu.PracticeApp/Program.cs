using Norbit.Study.Kgu.PracticeApp.Lessons;

namespace Norbit.Study.Kgu.PracticeApp;

/// <summary>
/// Консольное приложение с практическими заданиями курса.
/// </summary>
internal static class Program
{
	/// <summary>
	/// Номер, по которому приложение завершается.
	/// </summary>
	private const int ExitChoice = 0;

	/// <summary>
	/// Все задания по порядку тем. Номер в меню на единицу больше индекса.
	/// </summary>
	private static readonly MenuEntry[] Entries =
	{
		new MenuEntry("Среда разработки: числа от 1 до N", EnvironmentLesson.ShowNumberRow),
		new MenuEntry("Среда разработки: квадрат из звёздочек", EnvironmentLesson.ShowStarSquare),
		new MenuEntry("Типы данных: индекс массы тела", DataTypesLesson.ShowBodyMassIndex),
		new MenuEntry("Типы данных: случайный массив", DataTypesLesson.ShowRandomArray),
		new MenuEntry("Типы данных: средняя длина слова", DataTypesLesson.ShowAverageWordLength),
		new MenuEntry("Типы данных: структура и класс, ref и out", DataTypesLesson.ShowValueAndReferenceTypes),
		new MenuEntry("Типы данных: сборка мусора", DataTypesLesson.ShowGarbageCollection),
		new MenuEntry("Коллекции: частота слов", CollectionsLesson.ShowWordFrequency),
		new MenuEntry("Коллекции: динамический массив", CollectionsLesson.ShowDynamicArray),
		new MenuEntry("Коллекции: список, словарь, очередь, стек", CollectionsLesson.ShowStandardCollections),
		new MenuEntry("Коллекции: сравнение объектов", CollectionsLesson.ShowComparison),
		new MenuEntry("Коллекции: yield", CollectionsLesson.ShowYield),
		new MenuEntry("Делегаты: сортировка с делегатом сравнения", DelegatesLesson.ShowDelegateSort),
		new MenuEntry("Делегаты: события сортировщика", DelegatesLesson.ShowSortEvents),
		new MenuEntry("Делегаты: свой делегат, multicast, Func, Action, лямбды", DelegatesLesson.ShowDelegateTypes),
		new MenuEntry("Сериализация: сохранить посылки в JSON", SerializationLesson.ShowSave),
		new MenuEntry("Сериализация: загрузить посылки из JSON", SerializationLesson.ShowLoad),
		new MenuEntry("Сериализация: чтение и запись App.config", SerializationLesson.ShowConfig),
		new MenuEntry("LINQ: синтаксис запросов", LinqLesson.ShowQuerySyntax),
		new MenuEntry("LINQ: синтаксис методов", LinqLesson.ShowMethodSyntax),
		new MenuEntry("ООП: круг", OopLesson.ShowRound),
		new MenuEntry("ООП: пользователь", OopLesson.ShowUser),
		new MenuEntry("ООП: сотрудник", OopLesson.ShowEmployee),
		new MenuEntry("ООП: иерархия транспорта, интерфейс, события", OopLesson.ShowDeliveryHierarchy),
	};

	/// <summary>
	/// Крутит меню, пока не выбран выход. Все ошибки заданий ловятся здесь, в одном месте:
	/// печатается вся цепочка InnerException, и меню продолжает работу.
	/// </summary>
	private static void Main()
	{
		var isRunning = true;

		while (isRunning)
		{
			try
			{
				isRunning = RunMenuStep();
			}
			catch (Exception exception)
			{
				PrintError(exception);
				isRunning = exception is not EndOfStreamException;
			}
		}
	}

	/// <summary>
	/// Показывает меню и выполняет выбранное задание.
	/// </summary>
	/// <returns>False, если выбран выход.</returns>
	private static bool RunMenuStep()
	{
		ShowMenu();
		var choice = UserInput.AskInteger("Ваш выбор: ", ExitChoice, Entries.Length);

		if (choice == ExitChoice)
		{
			return false;
		}

		var entry = Entries[choice - 1];

		Console.WriteLine();
		Console.WriteLine($"=== {entry.Title} ===");
		entry.Run();

		return true;
	}

	/// <summary>
	/// Печатает исключение и все вложенные в него InnerException.
	/// </summary>
	/// <param name="exception">Пойманное исключение.</param>
	private static void PrintError(Exception exception)
	{
		Console.WriteLine();
		Console.WriteLine("!!! Ошибка:");

		var level = 0;

		for (var current = exception; current is not null; current = current.InnerException)
		{
			Console.WriteLine($"{new string(' ', level * 2)}{(level == 0 ? string.Empty : "└ причина: ")}{current.GetType().Name}: {current.Message}");
			level++;
		}
	}

	/// <summary>
	/// Печатает пронумерованный список заданий.
	/// </summary>
	private static void ShowMenu()
	{
		Console.WriteLine();

		for (var i = 0; i < Entries.Length; i++)
		{
			Console.WriteLine($"{i + 1,2} - {Entries[i].Title}");
		}

		Console.WriteLine($"{ExitChoice,2} - Выход");
	}
}
