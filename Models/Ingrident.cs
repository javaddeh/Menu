using System.ComponentModel.DataAnnotations;


namespace Menu.Models;

public class Ingrident
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; }
    
    public string UnitOfMeasurement { get; set; }
    public double Amount { get; set; }
 
    public int FoodId { get; set; }

}