using DO;

namespace DalApi;
public interface IStudent : ICrud<Student>
{
    int GetCode(int id, int testId);

}

