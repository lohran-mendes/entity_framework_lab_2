using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace entity_framework_lab_2.Models;

public class Endereco
{
    [Key]
    public required int Id { get; set; }
    
    [Required(ErrorMessage = "A rua é obrigatória")]
    public required string Rua { get; set; }
    
    [Required(ErrorMessage = "A cidade é obrigatória")]
    public required string Cidade { get; set; }
    
    [Required(ErrorMessage = "O estado é obrigatório")]
    public required string Estado { get; set; }
    
    [Required(ErrorMessage = "O número é obrigatório")]
    public required int Numero { get; set; }
    
    [ForeignKey("Pessoa")]
    public required int PessoaID { get; set; }
    public Pessoa? Pessoa { get; set; }
}