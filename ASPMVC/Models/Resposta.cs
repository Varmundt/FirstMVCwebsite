using System.ComponentModel.DataAnnotations;

namespace ASPMVC.Models;

public class Resposta
{
    [Required(ErrorMessage = "O Campo Nome deve ser informado")] 
    public string Nome { get; set; }
    [Required(ErrorMessage = "O Campo Email deve ser informado")]
    [EmailAddress(ErrorMessage = "O Campo Email não é valido")]
    public string Email { get; set; }
    [Required(ErrorMessage = "O Campo Resposta deve ser informado")]
    public bool? Sim { get; set; }
}