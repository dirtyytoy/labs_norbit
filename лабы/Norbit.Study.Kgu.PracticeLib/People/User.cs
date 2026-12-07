namespace Norbit.Study.Kgu.PracticeLib.People;

/// <summary>
/// Пользователь: ФИО и дата рождения, возраст вычисляется.
/// </summary>
public class User
{
	/// <summary>
	/// Создаёт пользователя.
	/// </summary>
	/// <param name="lastName">Фамилия.</param>
	/// <param name="firstName">Имя.</param>
	/// <param name="patronymic">Отчество, может быть пустым.</param>
	/// <param name="birthDate">Дата рождения, не позже сегодняшнего дня.</param>
	/// <exception cref="ArgumentException">Фамилия или имя пустые.</exception>
	/// <exception cref="ArgumentOutOfRangeException">Дата рождения в будущем.</exception>
	public User(string lastName, string firstName, string patronymic, DateOnly birthDate)
	{
		if (string.IsNullOrWhiteSpace(lastName))
		{
			throw new ArgumentException("Не указана фамилия.", nameof(lastName));
		}

		if (string.IsNullOrWhiteSpace(firstName))
		{
			throw new ArgumentException("Не указано имя.", nameof(firstName));
		}

		if (birthDate > DateOnly.FromDateTime(DateTime.Today))
		{
			throw new ArgumentOutOfRangeException(nameof(birthDate), birthDate, "Дата рождения не может быть в будущем.");
		}

		LastName = lastName.Trim();
		FirstName = firstName.Trim();
		Patronymic = patronymic?.Trim() ?? string.Empty;
		BirthDate = birthDate;
	}

	/// <summary>
	/// Создаёт пользователя без отчества. Вызывает основной конструктор через this.
	/// </summary>
	/// <param name="lastName">Фамилия.</param>
	/// <param name="firstName">Имя.</param>
	/// <param name="birthDate">Дата рождения.</param>
	public User(string lastName, string firstName, DateOnly birthDate)
		: this(lastName, firstName, string.Empty, birthDate)
	{
	}

	/// <summary>
	/// Фамилия.
	/// </summary>
	public string LastName { get; }

	/// <summary>
	/// Имя.
	/// </summary>
	public string FirstName { get; }

	/// <summary>
	/// Отчество, пустая строка, если его нет.
	/// </summary>
	public string Patronymic { get; }

	/// <summary>
	/// Дата рождения.
	/// </summary>
	public DateOnly BirthDate { get; }

	/// <summary>
	/// Полных лет на сегодня.
	/// </summary>
	public int Age => GetAge(DateOnly.FromDateTime(DateTime.Today));

	/// <summary>
	/// Фамилия, имя и отчество одной строкой.
	/// </summary>
	public string FullName => $"{LastName} {FirstName} {Patronymic}".TrimEnd();

	/// <summary>
	/// Считает, сколько полных лет исполнилось к заданной дате.
	/// </summary>
	/// <param name="date">Дата, на которую считается возраст.</param>
	/// <returns>Полных лет.</returns>
	public int GetAge(DateOnly date)
	{
		var age = date.Year - BirthDate.Year;

		if (BirthDate.AddYears(age) > date)
		{
			age--;
		}

		return age;
	}

	/// <inheritdoc />
	public override string ToString()
	{
		return $"{FullName}, родился(-ась) {BirthDate:dd.MM.yyyy}, возраст {Age}";
	}
}
