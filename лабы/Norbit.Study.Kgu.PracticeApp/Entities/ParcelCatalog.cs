namespace Norbit.Study.Kgu.PracticeApp.Entities;

/// <summary>
/// Готовый набор посылок для примеров.
/// </summary>
internal static class ParcelCatalog
{
	/// <summary>
	/// Создаёт новый список тестовых посылок.
	/// </summary>
	/// <returns>Список посылок.</returns>
	public static List<Parcel> Create()
	{
		return new List<Parcel>
		{
			new Parcel("Кострома, ул. Советская, 12", 2.5) { Size = new Dimensions(30, 20) },
			new Parcel("Ярославль, пр. Ленина, 8", 12.0) { Size = new Dimensions(60, 40) },
			new Parcel("Кострома, ул. Ивановская, 3", 0.4) { Size = new Dimensions(15, 10), IsFragile = true },
			new Parcel("Иваново, ул. Громобоя, 21", 7.8) { Size = new Dimensions(50, 30) },
			new Parcel("Ярославль, ул. Свободы, 44", 1.2) { Size = new Dimensions(20, 20), IsFragile = true },
			new Parcel("Кострома, мкр. Паново, 9", 25.0) { Size = new Dimensions(80, 60) },
			new Parcel("Владимир, ул. Мира, 5", 3.3) { Size = new Dimensions(35, 25), IsFragile = true },
			new Parcel("Иваново, пр. Шереметевский, 17", 0.9) { Size = new Dimensions(25, 15) }
		};
	}

	/// <summary>
	/// Город из адреса: всё, что до первой запятой.
	/// </summary>
	/// <param name="parcel">Посылка.</param>
	/// <returns>Название города.</returns>
	public static string GetCity(Parcel parcel)
	{
		return parcel.Address.Split(',')[0].Trim();
	}
}
