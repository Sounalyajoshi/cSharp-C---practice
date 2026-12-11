
using Microsoft.Extensions.DependencyInjection;
using StudentManagementSystem;

public class program
{
    static void Main()
    {

        ServiceCollection service = new ServiceCollection();

        service.AddTransient<Istudent ,Student>();

        service.AddTransient<School>();

        var provider = service.BuildServiceProvider();


        School school= provider.GetRequiredService<School>();

        school.ShowStudent();
    }
}
