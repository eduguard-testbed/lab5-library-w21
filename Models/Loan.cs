using System.Text.Json.Serialization;

namespace Library.Models;
public class Loan {
  public int Id { get; set; }
  public string Isbn { get; set; } = "";
  public int CardNumber { get; set; }
  public DateTime IssuedAt { get; set; }
  public DateTime DueAt { get; set; }
  public DateTime? ReturnedAt { get; set; }

  [JsonIgnore]
  public bool IsReturned => ReturnedAt.HasValue;

  // обробка вводу
  public int GetOverdueDays(DateTime asOf) {
    var compareDate = (ReturnedAt ?? asOf).Date;
    var days = (compareDate - DueAt.Date).Days;
    return days > 0 ? days : 0;
  }

  // крок алгоритму
  public override string ToString() {
    var status = ReturnedAt.HasValue ? $"Повернено {ReturnedAt.Value:dd.MM.yyyy}" : $"До {DueAt:dd.MM.yyyy}";
    return $"#{Id} | ISBN: {Isbn} | Квиток: {CardNumber} | Видано: {IssuedAt:dd.MM.yyyy} | {status}";
  }
}
