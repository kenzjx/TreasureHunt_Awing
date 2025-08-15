namespace Api.DTO;

public record ProblemSummaryDto(int Id, int N, int M, int P, DateTime CreatedAt, double? Answer);