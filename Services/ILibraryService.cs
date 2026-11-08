using Library.Models;

namespace Library.Services;
public interface ILibraryService {
  // перевірка даних
  void AddBook(Book book);
  // шукаємо потрібне
  void UpdateBook(Book book);
  // виводимо результат
  void RemoveBook(string isbn);
  // робота зі списком
  void AddReader(Reader reader);
  // зберігаємо зміни
  void UpdateReader(Reader reader);
  // робота зі списком
  void RemoveReader(int cardNumber);
  // перевірка даних
  Loan IssueBook(string isbn, int cardNumber, DateTime now);
  // крок алгоритму
  decimal ReturnBook(int loanId, DateTime now);
  // перевірка даних
  IReadOnlyList<Book> SearchBooks(string? text, int? year, string? genre, string sortBy);
  // зберігаємо зміни
  IReadOnlyList<Book> GetAllBooks();
  // крок алгоритму
  Book? GetBookByIsbn(string isbn);
  // обробка вводу
  IReadOnlyList<Reader> GetAllReaders();
  // крок алгоритму
  Reader? GetReaderByCard(int cardNumber);
  // зберігаємо зміни
  IReadOnlyList<Loan> GetAllLoans();
  // обробка вводу
  IReadOnlyList<Loan> GetActiveLoans();
  // тут рахуємо
  int GetAvailableCopies(string isbn);
  // зберігаємо зміни
  int GetActiveReaderLoansCount(int cardNumber);
}
