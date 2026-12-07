namespace Norbit.Study.Kgu.PracticeLib.Shapes;

/// <summary>
/// Круг. Отрицательный радиус не принимается, поэтому объект всегда корректен.
/// </summary>
public class Round
{
	// Радиус, всегда не меньше нуля.
	private double _radius;

	/// <summary>
	/// Создаёт круг.
	/// </summary>
	/// <param name="x">Абсцисса центра.</param>
	/// <param name="y">Ордината центра.</param>
	/// <param name="radius">Радиус, не меньше нуля.</param>
	/// <exception cref="ArgumentOutOfRangeException">Радиус отрицательный или не число.</exception>
	public Round(double x, double y, double radius)
	{
		X = x;
		Y = y;
		Radius = radius;
	}

	/// <summary>
	/// Абсцисса центра.
	/// </summary>
	public double X { get; set; }

	/// <summary>
	/// Ордината центра.
	/// </summary>
	public double Y { get; set; }

	/// <summary>
	/// Радиус.
	/// </summary>
	/// <exception cref="ArgumentOutOfRangeException">Радиус отрицательный или не число.</exception>
	public double Radius
	{
		get
		{
			return _radius;
		}

		set
		{
			if (!(value >= 0) || double.IsInfinity(value))
			{
				throw new ArgumentOutOfRangeException(nameof(value), value, "Радиус должен быть конечным неотрицательным числом.");
			}

			_radius = value;
		}
	}

	/// <summary>
	/// Длина окружности.
	/// </summary>
	public double Circumference => 2 * Math.PI * Radius;

	/// <summary>
	/// Площадь круга.
	/// </summary>
	public double Area => Math.PI * Radius * Radius;

	/// <inheritdoc />
	public override string ToString()
	{
		return $"Круг с центром ({X}; {Y}) и радиусом {Radius}";
	}
}
