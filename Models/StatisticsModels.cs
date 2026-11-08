namespace Library.Models;
public record BookPopularity(Book Book, int LoanCount);
public record OverdueReaderInfo(Reader Reader, int OverdueBooksCount, decimal TotalFine);
public record MonthlyLoanStat(int Month, string MonthName, int LoanCount);
