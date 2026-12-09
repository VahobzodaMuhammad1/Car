namespace Domain.Models;

public class Car
{
    public int Id{get;set;}
    public string Country{get;set;}=null!;
    public string Model{get;set;}=null!;
    public int Year{get;set;}
    public string Color{get;set;}=null!;
}
