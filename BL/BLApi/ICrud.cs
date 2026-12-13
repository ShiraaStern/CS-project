
namespace BlApi
{
    public interface ICrud<T>
    {
        int Create(T item);                              // הוספה
        T? Read(int id);                                 // שליפה לפי מזהה
        T? Read(Func<T, bool> filter);                   // שליפה לפי תנאי
        List<T?> ReadAll(Func<T, bool>? filter = null);  // שליפת הכול
        void Update(T item);                             // עדכון
        void Delete(int id);                             // מחיקה
    }
}
