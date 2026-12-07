namespace Norbit.Study.Kgu.PracticeLib.People;

/// <summary>
/// Сотрудник: пользователь, у которого есть должность и стаж.
/// </summary>
public class Employee : User
{
	/// <summary>
	/// Создаёт сотрудника. Общие поля заполняет базовый конструктор через base.
	/// </summary>
	/// <param name="lastName">Фамилия.</param>
	/// <param name="firstName">Имя.</param>
	/// <param name="patronymic">Отчество.</param>
	/// <param name="birthDate">Дата рождения.</param>
	/// <param name="position">Должность.</param>
	/// <param name="experienceYears">Стаж работы в годах.</param>
	/// <exception cref="ArgumentException">Должность пустая.</exception>
	/// <exception cref="ArgumentOutOfRangeException">Стаж отрицательный или больше возраста.</exception>
	public Employee(string lastName, string firstName, string patronymic, DateOnly birthDate, string position, int experienceYears)
		: base(lastName, firstName, patronymic, birthDate)
	{
		if (string.IsNullOrWhiteSpace(position))
		{
			throw new ArgumentException("Не указана должность.", nameof(position));
		}

		if ((experienceYears < 0) || (experienceYears > Age))
		{
			throw new ArgumentOutOfRangeException(nameof(experienceYears), experienceYears, "Стаж не может быть отрицательным или больше возраста.");
		}

		Position = position.Trim();
		ExperienceYears = experienceYears;
	}

	/// <summary>
	/// Создаёт сотрудника по данным готового пользователя.
	/// </summary>
	/// <param name="user">Пользователь.</param>
	/// <param name="position">Должность.</param>
	/// <param name="experienceYears">Стаж работы в годах.</param>
	public Employee(User user, string position, int experienceYears)
		: this(user.LastName, user.FirstName, user.Patronymic, user.BirthDate, position, experienceYears)
	{
	}

	/// <summary>
	/// Должность.
	/// </summary>
	public string Position { get; }

	/// <summary>
	/// Стаж работы в годах.
	/// </summary>
	public int ExperienceYears { get; }

	/// <inheritdoc />
	public override string ToString()
	{
		return $"{base.ToString()}; должность: {Position}, стаж {ExperienceYears} лет";
	}
}
