namespace Norbit.Study.Kgu.PracticeLib.Delivery;

/// <summary>
/// Грузовик: возит тяжёлое, но берёт плату за погрузку.
/// </summary>
public class Truck : Transport
{
	/// <summary>
	/// Грузоподъёмность по умолчанию, кг.
	/// </summary>
	private const double DefaultCapacityKg = 1500;

	/// <summary>
	/// Плата за погрузку.
	/// </summary>
	private const decimal LoadingFee = 300m;

	/// <summary>
	/// Создаёт грузовик стандартной грузоподъёмности. Вызывает другой конструктор через this.
	/// </summary>
	public Truck()
		: this(DefaultCapacityKg)
	{
	}

	/// <summary>
	/// Создаёт грузовик. Название и скорость передаёт базовому классу через base.
	/// </summary>
	/// <param name="capacityKg">Грузоподъёмность, кг.</param>
	/// <exception cref="ArgumentOutOfRangeException">Грузоподъёмность не положительная.</exception>
	public Truck(double capacityKg)
		: base("Грузовик", 60)
	{
		if (capacityKg <= 0)
		{
			throw new ArgumentOutOfRangeException(nameof(capacityKg), capacityKg, "Грузоподъёмность должна быть больше нуля.");
		}

		CapacityKg = capacityKg;
	}

	/// <summary>
	/// Грузоподъёмность, кг.
	/// </summary>
	public double CapacityKg { get; }

	/// <summary>
	/// Грузовик дешевле за километр.
	/// </summary>
	protected override decimal PricePerKm => base.PricePerKm / 2;

	/// <inheritdoc />
	public override bool CanCarry(double weightKg)
	{
		return (weightKg > 0) && (weightKg <= CapacityKg);
	}

	/// <summary>
	/// Базовая стоимость плюс плата за погрузку.
	/// </summary>
	/// <param name="weightKg">Вес в килограммах.</param>
	/// <param name="distanceKm">Расстояние в километрах.</param>
	/// <returns>Стоимость в рублях.</returns>
	public override decimal CalculateCost(double weightKg, double distanceKm)
	{
		return base.CalculateCost(weightKg, distanceKm) + LoadingFee;
	}

	/// <inheritdoc />
	public override string Describe()
	{
		return $"{base.Describe()}, грузоподъёмность {CapacityKg} кг";
	}
}
