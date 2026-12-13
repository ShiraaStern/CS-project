using DO;

namespace BO;

public class Test
{
    public int Id { get; init; }
    public Subjects Subject { get; set; }
    public DateTime Date { get; set; }
    public int NumQuestion { get; set; }
    public override string ToString() => this.ToStringProperty();
}