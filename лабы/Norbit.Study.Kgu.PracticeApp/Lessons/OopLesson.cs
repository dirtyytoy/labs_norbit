using Norbit.Study.Kgu.PracticeLib.Delivery;
using Norbit.Study.Kgu.PracticeLib.People;
using Norbit.Study.Kgu.PracticeLib.Shapes;

namespace Norbit.Study.Kgu.PracticeApp.Lessons;

/// <summary>
/// Задания темы "Объектно-ориентированное программирование".
/// </summary>
internal static class OopLesson
{
	/// <summary>
	/// Формат ввода даты рождения.
	/// </summary>
	private const string DateFormat = "dd.MM.yyyy";

	/// <summary>
	/// Наибольший стаж, который можно ввести.
	/// </summary>
	private const int MaxExperience = 80;

	/// <summary>
	/// Создаёт круг, меняет его и пробует задать неверный радиус.
	/// </summary>
	public static void ShowRound()
	{
		var round = new Round(1, -2, 3);
		PrintRound(round);

		round.Radius = 0.5;
		round.X = 10;
		PrintRound(round);

		try
		{
			round.Radius = -4;
		}
		catch (ArgumentOutOfRangeException exception)
		{
			Console.WriteLine($"Радиус -4 не принят: {exception.Message.Split(Environment.NewLine)[0]}");
		}

		try
		{
			_ = new Round(0, 0, double.NaN);
		}
		catch (ArgumentOutOfRangeException)
		{
			Console.WriteLine("Круг с радиусом NaN не создан.");
		}

		Console.Write("Объект остался корректным: ");
		PrintRound(round);
	}

	/// <summary>
	/// Спрашивает данные пользователя и печатает результат.
	/// </summary>
	public static void ShowUser()
	{
		var user = AskUser();
		Console.WriteLine($"ToString: {user}");
		Console.WriteLine($"Полных лет: {user.Age}");
	}

	/// <summary>
	/// Спрашивает данные сотрудника: пользователь плюс должность и стаж.
	/// </summary>
	public static void ShowEmployee()
	{
		var user = AskUser();
		var position = UserInput.AskLine("Должность: ");
		var experience = UserInput.AskInteger("Стаж работы, лет: ", 0, MaxExperience);

		try
		{
			Employee employee = new Employee(user, position, experience);
			User asUser = employee;
			Console.WriteLine($"Сотрудник: {employee}");
			Console.WriteLine($"Через ссылку на User вызывается тот же ToString: {asUser}");
		}
		catch (ArgumentException exception)
		{
			Console.WriteLine($"Сотрудник не создан: {exception.Message.Split(Environment.NewLine)[0]}");
		}
	}

	/// <summary>
	/// Иерархия транспорта: абстрактный класс, интерфейс, виртуальные методы, события.
	/// </summary>
	public static void ShowDeliveryHierarchy()
	{
		Transport[] fleet = { new WalkingCourier(), new Truck(), new Truck(500), new Drone() };
		const double Weight = 2.5;
		const double Distance = 12;

		foreach (var transport in fleet)
		{
			transport.Delivered += (sender, e) => Console.WriteLine($"  событие Delivered от {((Transport)sender!).Name}: {e.WeightKg} кг, {e.Cost} руб.");
			Console.WriteLine(transport.Describe());
			transport.Deliver(Weight, Distance);
		}

		Console.WriteLine($"Сравнение через интерфейс IDeliveryMethod, {Weight} кг на {Distance} км:");

		foreach (IDeliveryMethod method in fleet)
		{
			Console.WriteLine($"  {method.Name,-14} {method.CalculateCost(Weight, Distance),8} руб., в пути {method.EstimateTime(Distance):hh\\:mm}");
		}

		try
		{
			fleet[^1].Deliver(10, Distance);
		}
		catch (InvalidOperationException exception)
		{
			Console.WriteLine($"Ошибка: {exception.Message}");
		}

		Console.WriteLine($"Доставлено (private-поле читается через public-свойство): {string.Join(", ", fleet.Select(transport => $"{transport.Name} {transport.DeliveredCount}"))}");
		Console.WriteLine("Модификаторы: Tariffs — internal (из этой сборки не виден), конструктор Transport и PricePerKm — protected,");
		Console.WriteLine("_deliveredCount — private, Drone — sealed, сам урок — internal static.");
	}

	/// <summary>
	/// Спрашивает ФИО и дату рождения, пока пользователь не будет создан.
	/// </summary>
	/// <returns>Пользователь.</returns>
	private static User AskUser()
	{
		while (true)
		{
			var lastName = UserInput.AskLine("Фамилия: ");
			var firstName = UserInput.AskLine("Имя: ");
			var patronymic = UserInput.AskLine("Отчество (можно пусто): ");
			var birthDate = DateOnly.FromDateTime(UserInput.AskDate($"Дата рождения ({DateFormat}): ", DateFormat));

			try
			{
				return new User(lastName, firstName, patronymic, birthDate);
			}
			catch (ArgumentException exception)
			{
				Console.WriteLine($"Ошибка: {exception.Message.Split(Environment.NewLine)[0]} Повторите ввод.");
			}
		}
	}

	/// <summary>
	/// Печатает круг, длину окружности и площадь.
	/// </summary>
	/// <param name="round">Круг.</param>
	private static void PrintRound(Round round)
	{
		Console.WriteLine($"{round}: длина окружности {round.Circumference:F2}, площадь {round.Area:F2}");
	}
}
