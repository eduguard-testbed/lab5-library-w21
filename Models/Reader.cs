namespace Library.Models;
public class Reader {
  public int CardNumber { get; set; }
  public string FullName { get; set; } = "";
  public string Phone { get; set; } = "";
  public DateTime RegisteredAt { get; set; }

  // зберігаємо зміни
  public override string ToString() {
    return $"Квиток №{CardNumber}: {FullName}, тел. {Phone}, з {RegisteredAt:dd.MM.yyyy}";
  }
}
