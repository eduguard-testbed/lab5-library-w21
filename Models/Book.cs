using System.Text.Json.Serialization;

namespace Library.Models;
public class Book {
  public string Isbn { get; set; } = "";
  public string Title { get; set; } = "";
  public string Author { get; set; } = "";
  public int Year { get; set; }
  public string Genre { get; set; } = "";
  public int Copies { get; set; }

  [JsonIgnore]
  public string DisplayTitle => $"{Title} — {Author} ({Year})";

  // виводимо результат
  public override string ToString() {
    return $"[{Isbn}] {Title} | {Author} | {Year} | {Genre} | Примірників: {Copies}";
  }
}
