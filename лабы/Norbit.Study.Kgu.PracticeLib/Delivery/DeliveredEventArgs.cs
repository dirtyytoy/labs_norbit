namespace Norbit.Study.Kgu.PracticeLib.Delivery;

/// <summary>
/// Данные события о доставленной посылке.
/// </summary>
public class DeliveredEventArgs : EventArgs
{
	/// <summary>
	/// Создаёт данные события.
	/// </summary>
	/// <param name="weightKg">Вес посылки.</param>
	/// <param name="distanceKm">Расстояние.</param>
	/// <param name="cost">Стоимость доставки.</param>
	public DeliveredEventArgs(double weightKg, double distanceKm, decimal cost)
	{
		WeightKg = weightKg;
		DistanceKm = distanceKm;
		Cost = cost;
	}

	/// <summary>
	/// Вес посылки в килограммах.
	/// </summary>
	public double WeightKg { get; }

	/// <summary>
	/// Расстояние в километрах.
	/// </summary>
	public double DistanceKm { get; }

	/// <summary>
	/// Стоимость доставки в рублях.
	/// </summary>
	public decimal Cost { get; }
}
