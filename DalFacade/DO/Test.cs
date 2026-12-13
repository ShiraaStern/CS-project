namespace DO;

    public record Test
    (
        int Id,
        Subjects Subject,
        DateTime Date,
        int NumQuestion
    )


    {
        Test() : this(0, Subjects.Math, DateTime.Now, 0)
        {
        }
    }
    

