namespace Norbit.Study.Kgu.PracticeLib.Delivery;

/// <summary>
/// Способ доставки. Публичный интерфейс: виден и в других сборках.
/// </summary>
public interface IDeliveryMethod
{
	/// <summary>
	/// Название способа доставки.
	/// </summary>
	string Name { get; }

	/// <summary>
	/// Считает стоимость доставки.
	/// </summary>
	/// <param name="weightKg">Вес посылки в килограммах.</param>
	/// <param name="distanceKm">Расстояние в километрах.</param>
	/// <returns>Стоимость в рублях.</returns>
	decimal CalculateCost(double weightKg, double distanceKm);

	/// <summary>
	/// Оценивает время в пути.
	/// </summary>
	/// <param name="distanceKm">Расстояние в километрах.</param>
	/// <returns>Время в пути.</returns>
	TimeSpan EstimateTime(double distanceKm);
}
