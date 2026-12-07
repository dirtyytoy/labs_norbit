namespace Norbit.Study.Kgu.PracticeLib.Delivery;

/// <summary>
/// Общие тарифы. Класс internal: доступен только внутри этой библиотеки, консольное приложение его не видит.
/// </summary>
internal static class Tariffs
{
	/// <summary>
	/// Цена за километр по умолчанию.
	/// </summary>
	internal const decimal PricePerKm = 12m;

	/// <summary>
	/// Цена за килограмм веса.
	/// </summary>
	internal const decimal PricePerKg = 25m;

	/// <summary>
	/// Округляет сумму до копеек.
	/// </summary>
	/// <param name="amount">Сумма.</param>
	/// <returns>Округлённая сумма.</returns>
	internal static decimal ToMoney(decimal amount)
	{
		return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
	}
}
