using System.ComponentModel.DataAnnotations;

namespace Recipes.Models;

public class Cuisine
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву кухні")]
    [StringLength(100, ErrorMessage = "Назва кухні задовга")]
    public string Name { get; set; } = "";
}