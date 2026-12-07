namespace Menu.Models;

public class Food
{
    public int FoodId { get; set; }
    public string Name { get; set; }
    public List<Ingrident> Ingridents { get; set; }
    public string Recipe { get; set; }
}