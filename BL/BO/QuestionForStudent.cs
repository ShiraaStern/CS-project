namespace BO;

public class QuestionForStudent
{
    public int QuestionId { get; init; }  // איזו שאלה
    public int AnswerId { get; set; }    // איזו תשובה נבחרה

    public override string ToString() => this.ToStringProperty();
}