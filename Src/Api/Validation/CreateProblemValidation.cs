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
        var counts = new int[dto.P + 1]; // 0..p
        for (int i = 0; i < dto.N; i++)
        {
            if (dto.Matrix[i].Length != dto.M)
                return Results.BadRequest($"Hàng {i} đô dài không đúng");
            for (int j = 0; j < dto.M; j++)
            {
                int v = dto.Matrix[i][j];
                if (v < 1 || v > dto.P)
                    return Results.BadRequest($"ô ({i+1},{j+1}) = {v} không nằm trong khoảng [1,p]");
                counts[v]++;
            }
        }

        // p phải xuất hiện đúng 1 lần
        if (counts[dto.P] != 1)
            return Results.BadRequest("Phải có 1 giá trị bằng p");

        // Mỗi mức 1..p phải có ít nhất 1 ô
        for (int v = 1; v <= dto.P; v++)
            if (counts[v] == 0)
                return Results.BadRequest($"Bạn thiếu giá trị rương nào đó từ 1 đến p");

        return null;
    }
}