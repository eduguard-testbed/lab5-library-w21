using Library.Models;

namespace Library.Services;
public class StatisticsService {
  private static readonly string[] UkrainianMonths = {
    "Січень",
    "Лютий",
    "Березень",
    "Квітень",
    "Травень",
    "Червень",
    "Липень",
    "Серпень",
    "Вересень",
    "Жовтень",
    "Листопад",
    "Грудень"
  };
  private readonly ILibraryService _libraryService;
  public StatisticsService(ILibraryService libraryService) {
    _libraryService = libraryService ?? throw new ArgumentNullException(nameof(libraryService));
  }

  // шукаємо потрібне
  public IReadOnlyList<BookPopularity> GetTopPopularBooks(int topCount = 5) {
    if (topCount <= 0) {
      return Array.Empty<BookPopularity>();
    }

    var booksByIsbn = _libraryService.GetAllBooks().ToDictionary(b => b.Isbn, StringComparer.OrdinalIgnoreCase);
    return _libraryService.GetAllLoans().GroupBy(l => l.Isbn, StringComparer.OrdinalIgnoreCase).Where(g => booksByIsbn.ContainsKey(g.Key)).Select(g => new BookPopularity(booksByIsbn[g.Key], g.Count())).OrderByDescending(item => item.LoanCount).ThenBy(item => item.Book.Title, StringComparer.CurrentCultureIgnoreCase).Take(topCount).ToList();
  }

  // шукаємо потрібне
  public IReadOnlyList<OverdueReaderInfo> GetOverdueReaders(DateTime asOf) {
    var readersByCard = _libraryService.GetAllReaders().ToDictionary(r => r.CardNumber);
    return _libraryService.GetActiveLoans().Where(l => l.GetOverdueDays(asOf) > 0).GroupBy(l => l.CardNumber).Where(g => readersByCard.ContainsKey(g.Key)).Select(g => {
      var totalFine = g.Sum(l => l.GetOverdueDays(asOf) * LibraryService.DailyFineUah);
      return new OverdueReaderInfo(readersByCard[g.Key], g.Count(), totalFine);
    }).OrderByDescending(info => info.TotalFine).ThenBy(info => info.Reader.FullName, StringComparer.CurrentCultureIgnoreCase).ToList();
  }

  // тут рахуємо
  public double GetAverageLoanDurationDays() {
    var returnedLoans = _libraryService.GetAllLoans().Where(l => l.ReturnedAt.HasValue).ToList();
    if (returnedLoans.Count == 0) {
      return 0.0;
    }

    return returnedLoans.Average(l => Math.Max(0.0, (l.ReturnedAt!.Value - l.IssuedAt).TotalDays));
  }

  // допоміжний метод
  public IReadOnlyList<MonthlyLoanStat> GetMonthlyLoanCounts(int year) {
    var countsByMonth = _libraryService.GetAllLoans().Where(l => l.IssuedAt.Year == year).GroupBy(l => l.IssuedAt.Month).ToDictionary(g => g.Key, g => g.Count());
    return Enumerable.Range(1, 12).Select(month => new MonthlyLoanStat(month, UkrainianMonths[month - 1], countsByMonth.GetValueOrDefault(month, 0))).ToList();
  }
}
