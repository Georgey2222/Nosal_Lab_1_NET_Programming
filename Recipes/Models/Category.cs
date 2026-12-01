using System.ComponentModel.DataAnnotations;

namespace Recipes.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву категорії")]
    [StringLength(100, ErrorMessage = "Назва категорії задовга")]
    public string Name { get; set; } = "";
}