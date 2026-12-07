namespace Norbit.Study.Kgu.PracticeLib.Delivery;

/// <summary>
/// Пеший курьер. Стоимость считает базовым методом, ничего не переопределяя.
/// </summary>
public class WalkingCourier : Transport
{
	/// <summary>
	/// Наибольший вес, который унесёт курьер.
	/// </summary>
	private const double MaxWeightKg = 10;

	/// <summary>
	/// Создаёт курьера.
	/// </summary>
	public WalkingCourier()
		: base("Пеший курьер", 5)
	{
	}

	/// <inheritdoc />
	public override bool CanCarry(double weightKg)
	{
		return (weightKg > 0) && (weightKg <= MaxWeightKg);
	}
}
