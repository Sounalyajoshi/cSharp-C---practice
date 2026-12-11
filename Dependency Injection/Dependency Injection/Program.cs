
using Dependency_Injection;

using Microsoft.Extensions.DependencyInjection;

public class Program
{
    static void Main()
    {
        ServiceCollection services = new ServiceCollection();

       


        services.AddTransient<IBook, Book>();
        //register the library class
        services.AddTransient<Library>();

        var provider = services.BuildServiceProvider();
      
        Library library = provider.GetRequiredService<Library>();
        library.getBook();




    }
}