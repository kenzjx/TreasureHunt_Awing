using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Api.Model;

public class Result
{
    public int Id { get; set; }
    [ForeignKey(nameof(Problem))]
    public int ProblemId { get; set; }
    // [JsonNumberHandling(JsonNumberHandling.AllowNamedFloatingPointLiterals)]
    public double Answer { get; set; }

    public Problem? Problem { get; set; }
}