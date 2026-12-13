using DO;

namespace BO;

public class Question
{
    public int Id { get; init; }
    public Subjects Subject { get; set; }
    public string? Content { get; set; }
    public int Correct { get; set; }   // מזהה התשובה הנכונה
    public List<Answer> Answer { get; set; } = new();
    public override string ToString() => this.ToStringProperty();
}