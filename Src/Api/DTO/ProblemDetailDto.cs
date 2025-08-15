namespace Api.DTO;

public record ProblemDetailDto(int Id, int N, int M, int P, int[][] Matrix, DateTime CreatedAt, double? Answer);