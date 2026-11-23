using System.ComponentModel.DataAnnotations;
using PFXT.Controls;

namespace PFXT.Models.Tools;

public class CapsuleM
{
    public int Id { get; set; }
    [MaxLength(50)] public string? Info { get; set; }
    public CapsuleType? Type { get; set; }
}