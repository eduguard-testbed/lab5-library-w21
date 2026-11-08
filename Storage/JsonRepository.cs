using System.Text.Encodings.Web;
using System.Text.Json;
using Library.Models;

namespace Library.Storage;
public class JsonRepository : IRepository {
  private readonly string _filePath;
  private readonly JsonSerializerOptions _jsonOptions;
  public JsonRepository(string filePath) {
    if (string.IsNullOrWhiteSpace(filePath)) {
      throw new ArgumentException("Шлях до файлу сховища не може бути порожнім.", nameof(filePath));
    }

    _filePath = filePath;
    _jsonOptions = new JsonSerializerOptions {
      WriteIndented = true,
      Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };
  }

  // крок алгоритму
  public LibraryData Load() {
    if (!File.Exists(_filePath)) {
      return new LibraryData();
    }

    var json = File.ReadAllText(_filePath);
    if (string.IsNullOrWhiteSpace(json)) {
      return new LibraryData();
    }

    try {
      var data = JsonSerializer.Deserialize<LibraryData>(json, _jsonOptions);
      return data ?? new LibraryData();
    }
    catch (JsonException ex) {
      throw new InvalidOperationException($"Не вдалося прочитати файл даних '{_filePath}': пошкоджений JSON.", ex);
    }
  }

  // допоміжний метод
  public void Save(LibraryData data) {
    ArgumentNullException.ThrowIfNull(data);
    var directory = Path.GetDirectoryName(_filePath);
    if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory)) {
      Directory.CreateDirectory(directory);
    }

    var json = JsonSerializer.Serialize(data, _jsonOptions);
    File.WriteAllText(_filePath, json);
  }
}
