using System.ComponentModel.DataAnnotations.Schema;

namespace Api.Model;

public class Result
{
    public int Id { get; set; }
    [ForeignKey(nameof(Problem))]
    public int ProblemId { get; set; }
    public double Answer { get; set; }

    public Problem? Problem { get; set; }
}