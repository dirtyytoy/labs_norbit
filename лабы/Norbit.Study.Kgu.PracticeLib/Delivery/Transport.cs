namespace Norbit.Study.Kgu.PracticeLib.Delivery;

/// <summary>
/// Абстрактный транспорт для доставки посылок. Создать можно только наследника.
/// </summary>
public abstract class Transport : IDeliveryMethod
{
	// Сколько посылок доставлено. private: виден только этому классу.
	private int _deliveredCount;

	/// <summary>
	/// Конструктор protected: вызывается только из наследников через base.
	/// </summary>
	/// <param name="name">Название.</param>
	/// <param name="speedKmh">Средняя скорость, км/ч.</param>
	/// <exception cref="ArgumentException">Название пустое.</exception>
	/// <exception cref="ArgumentOutOfRangeException">Скорость не положительная.</exception>
	protected Transport(string name, double speedKmh)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentException("Не указано название транспорта.", nameof(name));
		}

		if (speedKmh <= 0)
		{
			throw new ArgumentOutOfRangeException(nameof(speedKmh), speedKmh, "Скорость должна быть больше нуля.");
		}

		Name = name;
		SpeedKmh = speedKmh;
	}

	/// <summary>
	/// Посылка доставлена.
	/// </summary>
	public event EventHandler<DeliveredEventArgs>? Delivered;

	/// <inheritdoc />
	public string Name { get; }

	/// <summary>
	/// Средняя скорость, км/ч.
	/// </summary>
	public double SpeedKmh { get; }

	/// <summary>
	/// Сколько посылок доставлено. Читать можно всем, менять — только этому классу.
	/// </summary>
	public int DeliveredCount => _deliveredCount;

	/// <summary>
	/// Цена за километр. protected: доступна наследникам, но не внешнему коду.
	/// </summary>
	protected virtual decimal PricePerKm => Tariffs.PricePerKm;

	/// <summary>
	/// Может ли транспорт взять посылку такого веса. Каждый наследник решает сам.
	/// </summary>
	/// <param name="weightKg">Вес в килограммах.</param>
	/// <returns>True, если посылку можно взять.</returns>
	public abstract bool CanCarry(double weightKg);

	/// <summary>
	/// Базовый расчёт стоимости: километры плюс килограммы. Наследники могут его изменить.
	/// </summary>
	/// <param name="weightKg">Вес в килограммах.</param>
	/// <param name="distanceKm">Расстояние в километрах.</param>
	/// <returns>Стоимость в рублях.</returns>
	public virtual decimal CalculateCost(double weightKg, double distanceKm)
	{
		return Tariffs.ToMoney((PricePerKm * (decimal)distanceKm) + (Tariffs.PricePerKg * (decimal)weightKg));
	}

	/// <inheritdoc />
	public TimeSpan EstimateTime(double distanceKm)
	{
		return TimeSpan.FromHours(distanceKm / SpeedKmh);
	}

	/// <summary>
	/// Описание транспорта. Наследники дополняют его, вызывая base.Describe().
	/// </summary>
	/// <returns>Текст описания.</returns>
	public virtual string Describe()
	{
		return $"{Name}, {SpeedKmh} км/ч";
	}

	/// <summary>
	/// Доставляет посылку: проверяет вес, считает стоимость, поднимает событие.
	/// </summary>
	/// <param name="weightKg">Вес в килограммах.</param>
	/// <param name="distanceKm">Расстояние в километрах.</param>
	/// <returns>Стоимость доставки.</returns>
	/// <exception cref="InvalidOperationException">Посылка слишком тяжёлая для этого транспорта.</exception>
	public decimal Deliver(double weightKg, double distanceKm)
	{
		if (!CanCarry(weightKg))
		{
			throw new InvalidOperationException($"{Name} не может везти посылку весом {weightKg} кг.");
		}

		var cost = CalculateCost(weightKg, distanceKm);
		_deliveredCount++;
		OnDelivered(new DeliveredEventArgs(weightKg, distanceKm, cost));

		return cost;
	}

	/// <summary>
	/// Поднимает событие <see cref="Delivered"/>. protected virtual — обычный шаблон для событий.
	/// </summary>
	/// <param name="e">Данные события.</param>
	protected virtual void OnDelivered(DeliveredEventArgs e)
	{
		Delivered?.Invoke(this, e);
	}

	/// <inheritdoc />
	public override string ToString()
	{
		return Describe();
	}
}
