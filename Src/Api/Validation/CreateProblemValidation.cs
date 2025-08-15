using Api.DTO;

namespace Api.Validation;

public class CreateProblemValidation
{
    public IResult? Validate(CreateProblemDto dto)
    {
        if(dto.N >= 1 && dto.N >  500 || dto.M < 1 || dto.M > 500) return Results.BadRequest("n, m trong khoảng từ 1 đến 500");
        
        if(dto.P < 1 || dto.P > dto.N * dto.M) return Results.BadRequest("p nằm trong khoảng 1 đến n * m");

        if (dto.Matrix.Length != dto.N)
            return Results.BadRequest("độ dài ma trận không hợp lệ!")
                ;
        int countP = 0;
        for (int i = 0; i < dto.N; i++)
        {
            if (dto.Matrix[i].Length != dto.M) return Results.BadRequest($"Hàng {i} không khớp!");
            
            for (int j = 0; j < dto.M; j++)
            {
                int v = dto.Matrix[i][j];
                if (v < 1 || v > dto.P) return Results.BadRequest($"Ô ({i+1},{j+1}) = {v} nằm trong khoảng [1,p]");
                if (v == dto.P) countP++;
            }
        }
        
        if (countP != 1) return Results.BadRequest("Phải có 1 ô bằng với p");
        return null;
    }
}