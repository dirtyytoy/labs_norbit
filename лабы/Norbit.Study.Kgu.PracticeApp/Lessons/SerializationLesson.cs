using System.Configuration;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Norbit.Study.Kgu.PracticeApp.Entities;

namespace Norbit.Study.Kgu.PracticeApp.Lessons;

/// <summary>
/// Задания темы "Сериализация" и работа с App.config.
/// </summary>
internal static class SerializationLesson
{
	/// <summary>
	/// Ключ App.config с путём к файлу посылок.
	/// </summary>
	private const string FileKey = "ParcelsFile";

	/// <summary>
	/// Ключ App.config со временем последнего сохранения.
	/// </summary>
	private const string SavedAtKey = "LastSavedAt";

	/// <summary>
	/// Секция настроек приложения.
	/// </summary>
	private const string AppSettingsSection = "appSettings";

	/// <summary>
	/// Настройки JSON: отступы, поля структур и кириллица без экранирования.
	/// </summary>
	private static readonly JsonSerializerOptions JsonOptions = new()
	{
		WriteIndented = true,
		IncludeFields = true,
		Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
	};

	/// <summary>
	/// Сохраняет одну посылку и список посылок в JSON.
	/// </summary>
	public static void ShowSave()
	{
		var single = new Parcel("Кострома, ул. Мира, 1", 1.5) { Size = new Dimensions(10, 10), IsFragile = true };
		Console.WriteLine("Один объект в JSON:");
		Console.WriteLine(JsonSerializer.Serialize(single, JsonOptions));

		var path = GetParcelsPath();
		var parcels = ParcelCatalog.Create();
		File.WriteAllText(path, JsonSerializer.Serialize(parcels, JsonOptions));
		Console.WriteLine($"Коллекция из {parcels.Count} посылок сохранена в {path}");

		WriteSetting(SavedAtKey, DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
		Console.WriteLine($"В App.config записано {SavedAtKey} = {ConfigurationManager.AppSettings[SavedAtKey]}");
	}

	/// <summary>
	/// Читает посылки из JSON-файла, путь к которому указан в App.config.
	/// </summary>
	public static void ShowLoad()
	{
		var path = GetParcelsPath();

		if (!File.Exists(path))
		{
			Console.WriteLine($"Файла {path} нет. Сначала выполните сохранение.");

			return;
		}

		try
		{
			var parcels = JsonSerializer.Deserialize<List<Parcel>>(File.ReadAllText(path), JsonOptions) ?? new List<Parcel>();
			Console.WriteLine($"Из {path} прочитано посылок: {parcels.Count} (сохранено {ConfigurationManager.AppSettings[SavedAtKey]})");

			foreach (var parcel in parcels)
			{
				Console.WriteLine($"  {parcel}");
			}
		}
		catch (JsonException exception)
		{
			Console.WriteLine($"Файл повреждён: {exception.Message}");
		}
	}

	/// <summary>
	/// Читает все параметры App.config и меняет путь к файлу посылок.
	/// </summary>
	public static void ShowConfig()
	{
		var configPath = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None).FilePath;
		Console.WriteLine($"Файл настроек: {configPath}");
		PrintSettings();

		var newFile = UserInput.AskLine($"Новое значение {FileKey} (Enter — оставить как есть): ").Trim();

		if (newFile.Length > 0)
		{
			WriteSetting(FileKey, newFile);
			Console.WriteLine("Параметр записан, настройки после перечитывания:");
			PrintSettings();
		}
	}

	/// <summary>
	/// Полный путь к файлу посылок из App.config. Относительный путь считается от папки программы.
	/// </summary>
	/// <returns>Полный путь.</returns>
	/// <exception cref="ConfigurationErrorsException">Параметр не задан.</exception>
	private static string GetParcelsPath()
	{
		var file = ConfigurationManager.AppSettings[FileKey];

		if (string.IsNullOrWhiteSpace(file))
		{
			throw new ConfigurationErrorsException($"В App.config не задан параметр {FileKey}.");
		}

		return Path.Combine(AppContext.BaseDirectory, file);
	}

	/// <summary>
	/// Записывает параметр в App.config и сразу перечитывает секцию.
	/// </summary>
	/// <param name="key">Ключ.</param>
	/// <param name="value">Значение.</param>
	private static void WriteSetting(string key, string value)
	{
		var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
		var settings = config.AppSettings.Settings;

		if (settings[key] is null)
		{
			settings.Add(key, value);
		}
		else
		{
			settings[key].Value = value;
		}

		config.Save(ConfigurationSaveMode.Modified);
		ConfigurationManager.RefreshSection(AppSettingsSection);
	}

	/// <summary>
	/// Печатает все параметры секции appSettings.
	/// </summary>
	private static void PrintSettings()
	{
		foreach (var key in ConfigurationManager.AppSettings.AllKeys)
		{
			Console.WriteLine($"  {key} = {ConfigurationManager.AppSettings[key]}");
		}
	}
}
