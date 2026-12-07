using Norbit.Study.Kgu.PracticeApp.Entities;

namespace Norbit.Study.Kgu.PracticeApp.Lessons;

/// <summary>
/// Задания темы "LINQ".
/// </summary>
internal static class LinqLesson
{
	/// <summary>
	/// Посылка тяжелее этого веса считается тяжёлой.
	/// </summary>
	private const double HeavyWeight = 5;

	/// <summary>
	/// Размер страницы в примере с Skip и Take.
	/// </summary>
	private const int PageSize = 3;

	/// <summary>
	/// Фильтрация, анонимные типы и группировка в синтаксисе запросов.
	/// </summary>
	public static void ShowQuerySyntax()
	{
		var parcels = ParcelCatalog.Create();

		var heavy =
			from parcel in parcels
			where parcel.Weight > HeavyWeight
			orderby parcel.Weight descending
			select new { City = ParcelCatalog.GetCity(parcel), parcel.Weight };

		Console.WriteLine($"Тяжелее {HeavyWeight} кг (where, orderby, анонимный тип):");

		foreach (var item in heavy)
		{
			Console.WriteLine($"  {item.City}: {item.Weight} кг");
		}

		var byCity =
			from parcel in parcels
			group parcel by ParcelCatalog.GetCity(parcel) into cityGroup
			let totalWeight = cityGroup.Sum(parcel => parcel.Weight)
			orderby cityGroup.Key
			select new { City = cityGroup.Key, Count = cityGroup.Count(), TotalWeight = totalWeight };

		Console.WriteLine("Группировка по городам (group by, let):");

		foreach (var group in byCity)
		{
			Console.WriteLine($"  {group.City}: посылок {group.Count}, общий вес {group.TotalWeight} кг");
		}

		var tariffs = new[]
		{
			new { City = "Кострома", Days = 1 },
			new { City = "Ярославль", Days = 2 },
			new { City = "Иваново", Days = 2 }
		};

		var withDays =
			from parcel in parcels
			join tariff in tariffs on ParcelCatalog.GetCity(parcel) equals tariff.City
			where parcel.IsFragile
			select $"{parcel.Address} — {tariff.Days} дн.";

		Console.WriteLine("Хрупкие посылки со сроком доставки (join):");
		Console.WriteLine($"  {string.Join(Environment.NewLine + "  ", withDays)}");
	}

	/// <summary>
	/// Те же приёмы и стандартные операторы в синтаксисе методов.
	/// </summary>
	public static void ShowMethodSyntax()
	{
		var parcels = ParcelCatalog.Create();

		var light = parcels
			.Where(parcel => parcel.Weight <= HeavyWeight)
			.OrderBy(parcel => ParcelCatalog.GetCity(parcel))
			.ThenBy(parcel => parcel.Weight)
			.Select(parcel => new { City = ParcelCatalog.GetCity(parcel), parcel.Weight, Area = parcel.Size.Area })
			.ToList();

		Console.WriteLine($"Лёгкие посылки (Where, OrderBy, ThenBy, Select, ToList): {light.Count}");
		light.ForEach(item => Console.WriteLine($"  {item.City}, {item.Weight} кг, площадь {item.Area} см²"));

		var groups = parcels
			.GroupBy(parcel => parcel.IsFragile)
			.Select(group => new { Fragile = group.Key, Count = group.Count(), Average = group.Average(parcel => parcel.Weight) })
			.ToArray();

		Console.WriteLine("GroupBy по хрупкости:");

		foreach (var group in groups)
		{
			Console.WriteLine($"  {(group.Fragile ? "хрупкие" : "обычные")}: {group.Count} шт., средний вес {group.Average:F2} кг");
		}

		var secondPage = parcels.Skip(PageSize).Take(PageSize).Select(parcel => parcel.Weight);
		Console.WriteLine($"Вторая страница по {PageSize} (Skip, Take): {string.Join(", ", secondPage)}");

		Console.WriteLine($"Any — есть ли посылки из Владимира: {parcels.Any(parcel => ParcelCatalog.GetCity(parcel) == "Владимир")}");
		Console.WriteLine($"All — все ли легче 30 кг: {parcels.All(parcel => parcel.Weight < 30)}");
		Console.WriteLine($"First — первая хрупкая: {parcels.First(parcel => parcel.IsFragile)}");

		var fromMoscow = parcels.FirstOrDefault(parcel => ParcelCatalog.GetCity(parcel) == "Москва");
		Console.WriteLine($"FirstOrDefault — из Москвы: {fromMoscow?.ToString() ?? "нет (null)"}");

		Console.WriteLine($"Count, Sum, Max, Min: {parcels.Count(parcel => parcel.IsFragile)} хрупких, всего {parcels.Sum(parcel => parcel.Weight):F1} кг, от {parcels.Min(parcel => parcel.Weight)} до {parcels.Max(parcel => parcel.Weight)} кг");
		Console.WriteLine($"Distinct городов: {string.Join(", ", parcels.Select(ParcelCatalog.GetCity).Distinct())}");

		var heaviestByCity = parcels
			.GroupBy(ParcelCatalog.GetCity)
			.ToDictionary(group => group.Key, group => group.MaxBy(parcel => parcel.Weight)!.Weight);

		Console.WriteLine($"ToDictionary — самая тяжёлая по городу: {string.Join("; ", heaviestByCity.Select(pair => $"{pair.Key} {pair.Value}"))}");

		var deferred = parcels.Where(parcel => parcel.Weight > 20);
		parcels.Add(new Parcel("Кострома, ул. Новая, 1", 40));
		Console.WriteLine($"Отложенное выполнение: запрос создан до Add, а видит {deferred.Count()} посылки");
	}
}
