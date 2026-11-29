using Generics.Interfaces;

namespace Generics.Models;

public class Course : IHasId
{

    public int Id { get; set; }
    public string Title { get; set; }
    public decimal Price { get; set; }

    public Course(int id, string title, decimal price)
    {
        Id = id;
        Title = title;
        Price = price;
    }

}
