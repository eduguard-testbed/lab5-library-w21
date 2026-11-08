using System.Text;
using Library.Services;
using Library.Storage;
using Library.UI;

namespace Library;
public static class Program {
  private const string DataFileName = "library_data.json";
  // робота зі списком
  public static void Main() {
    Console.OutputEncoding = Encoding.UTF8;
    Console.InputEncoding = Encoding.UTF8;
    try {
      IRepository repository = new JsonRepository(DataFileName);
      var libraryService = new LibraryService(repository);
      libraryService.SeedSampleDataIfEmpty();
      var statisticsService = new StatisticsService(libraryService);
      var ui = new LibraryConsoleUI(libraryService, statisticsService);
      ui.Run();
    }
    catch (Exception ex) {
      Console.WriteLine($"Критична помилка запуску: {ex.Message}");
    }
  }
}
