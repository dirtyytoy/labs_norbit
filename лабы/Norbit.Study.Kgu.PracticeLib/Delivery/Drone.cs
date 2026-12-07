namespace Norbit.Study.Kgu.PracticeLib.Delivery;

/// <summary>
/// Дрон. Класс sealed: от него наследоваться нельзя.
/// </summary>
public sealed class Drone : Transport
{
	/// <summary>
	/// Наибольший вес для дрона.
	/// </summary>
	private const double MaxWeightKg = 3;

	/// <summary>
	/// Наценка за срочность.
	/// </summary>
	private const decimal Markup = 1.5m;

	/// <summary>
	/// Создаёт дрон.
	/// </summary>
	public Drone()
		: base("Дрон", 80)
	{
	}

	/// <inheritdoc />
	public override bool CanCarry(double weightKg)
	{
		return (weightKg > 0) && (weightKg <= MaxWeightKg);
	}

	/// <summary>
	/// Базовая стоимость с наценкой за срочность.
	/// </summary>
	/// <param name="weightKg">Вес в килограммах.</param>
	/// <param name="distanceKm">Расстояние в километрах.</param>
	/// <returns>Стоимость в рублях.</returns>
	public override decimal CalculateCost(double weightKg, double distanceKm)
	{
		return Tariffs.ToMoney(base.CalculateCost(weightKg, distanceKm) * Markup);
	}

	/// <inheritdoc />
	protected override void OnDelivered(DeliveredEventArgs e)
	{
		Console.WriteLine("  (дрон вернулся на базу)");
		base.OnDelivered(e);
	}
}
