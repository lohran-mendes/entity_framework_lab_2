using System.ComponentModel.DataAnnotations;

namespace entity_framework_lab_2.Models;

public class Pessoa
{
    [Key]
    public int Id { get; set; }
    
    [Required(ErrorMessage = "O nome é obrigatório")]
    public string Nome { get; set; }
    
    public Endereco? Endereco { get; set; }
}