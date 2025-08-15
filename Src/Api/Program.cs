using System.Text.Json;
using Api.DTO;
using Api.Model;
using Api.Validation;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TreasureContext>(opt =>
{
    opt.UseSqlite("Data Source=treasure.db");
});
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("dev", p => p
            .AllowAnyHeader()
            .AllowAnyMethod().AllowAnyOrigin())
        ;
});
var app = builder.Build();
app.UseCors("dev");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TreasureContext>();
    db.Database.EnsureCreated();
}

app.MapGet("/api/problems", async (TreasureContext db) =>
{
    var p = await db.Problems.Include(x => x.Result)
        .ToListAsync();
  
    return Results.Ok(p.Select(p => new ProblemDetailDto(p.Id, p.N, p.M, p.P,
        JsonSerializer.Deserialize<int[][]>(p.MatrixJson), p.CreatedAt, p.Result?.Answer)));
});

app.MapGet("/api/problems/{id:int}", async (int id, TreasureContext db) =>
{
    var p = await db.Problems.Include(x => x.Result).FirstOrDefaultAsync(x => x.Id == id);
    if (p == null) return Results.NotFound();
    var matrix = JsonSerializer.Deserialize<int[][]>(p.MatrixJson) ?? Array.Empty<int[]>();
    return Results.Ok(new ProblemDetailDto(p.Id, p.N, p.M, p.P, matrix, p.CreatedAt, p.Result?.Answer));
});

app.MapPost("/api/problems/{id:int}/solve", async (int id, TreasureContext db) =>
{
    var p = await db.Problems.Include(x => x.Result).FirstOrDefaultAsync(x => x.Id == id);
    if (p == null) return Results.NotFound();
    var validation = new CreateProblemValidation().Validate(new CreateProblemDto(p.N, p.M, p.P,
        JsonSerializer.Deserialize<int[][]>(p.MatrixJson) ));
    if (validation is not null)
    {
        return validation;
    }
    
    var matrix = JsonSerializer.Deserialize<int[][]>(p.MatrixJson) ?? Array.Empty<int[]>();

    var ans = CaculatorTretureHunt(p.N, p.M, p.P, matrix);

    if (p.Result == null) db.Results.Add(new Result { ProblemId = p.Id, Answer = ans });
    else p.Result.Answer = ans;
    await db.SaveChangesAsync();

    return Results.Ok(new { p.Id, Answer = ans });
});

app.MapPost("api/problems", async (CreateProblemDto dto, TreasureContext db) =>
{
    var validation = new CreateProblemValidation().Validate(dto);
    if (validation is not null)
    {
        return validation;
    }

    var treatureHunt = new Problem()
    {
        N = dto.N,
        M = dto.M,
        P = dto.P,
        MatrixJson = JsonSerializer.Serialize(dto.Matrix)
    };
    
    db.Problems.Add(treatureHunt);
    
    await db.SaveChangesAsync();
    
    double ans = CaculatorTretureHunt(dto.N, dto.M, dto.P, dto.Matrix);

    var res = new Result { ProblemId = treatureHunt.Id, Answer = ans };
    db.Results.Add(res);
    await db.SaveChangesAsync();
    return Results.Created($"/api/problems/{treatureHunt.Id}", new { treatureHunt.Id, Answer = ans });
});

static double CaculatorTretureHunt(int n, int m, int p, int[][] a)
{
    // Khởi tạo và gom các layer(tâng) từ 0 đến p;
    var layerLand = new List<(int p, int v)>[p + 1];

    for (int v = 0; v < p + 1; v++)
    {
        layerLand[v] = new List<(int, int)>();
    }

    for (int i = 0; i < n; i++)
    {
        for (int j = 0; j < m; j++)
        {
            layerLand[a[i][j]].Add((i + 1, j + 1));
        }
    }
    
    // Hàm Tính toán Eculid
    double Dist((int r, int c) A, (int r, int c) B)
        => Math.Sqrt((A.r - B.r) * (A.r - B.r) + (A.c - B.c) * (A.c - B.c));
// Bắt đầu đi từ 1 : 1
    var start = (r: 1, c: 1);
    
    //Lấy layer đang có p nhỏ nhất
    var dpPrev = new double[layerLand[1].Count];
    // Tính khoảng cách từ 1 : 1 đến các điểm p nhỏ nhất
    for (int j = 0; j < layerLand[1].Count; j++)
    {
        dpPrev[j] = Dist(start, layerLand[1][j]);
    }

    for (int v = 2; v <= p; v++)
    {
        // tất cả ô có giá trị layer tiếp theo
        var cur = layerLand[v];
        // tất cả ô có giá trị ô trước đó.
        var prev = layerLand[v - 1];
        // Khởi tạo biến tính toán tương đương với các điểm
        var dpCur = new double[cur.Count];
        for (int j = 0; j < cur.Count; j++)
        {
            // Tạo biến tạm lưu giá trị tốt nhất.
            double best = double.MaxValue;
            // giống với tính toán từ start đến p nhỏ nhất
            for (int iPrev = 0; iPrev < prev.Count; iPrev++)
            {
                // tính toán từng điểm từ giá trị trước đó đến giá trị tiếp theo
                double cand = dpPrev[iPrev] + Dist(prev[iPrev], cur[j]);
                // so sánh với giá trị tính toán gán lại
                if (cand < best) best = cand;
            }
            // tiếp tục cho đến hêt bài gối con.
            dpCur[j] = best;
        }
        dpPrev = dpCur;
    }
    return dpPrev.Length == 1 ? dpPrev[0] : dpPrev.Min();
}

app.MapGet("/", () => "Hello World!");

app.Run();
