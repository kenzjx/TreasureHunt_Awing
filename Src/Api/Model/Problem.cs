using System.ComponentModel.DataAnnotations;

namespace Api.Model;

public class Problem
{
    public int Id { get; set; }
    [Range(1, 500)] public int N { get; set; }
    [Range(1, 500)] public int M { get; set; }
    [Range(1, int.MaxValue)] public int P { get; set; }
    [Required] public string MatrixJson { get; set; } = string.Empty; // stores int[][] as JSON
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Result? Result { get; set; }
}