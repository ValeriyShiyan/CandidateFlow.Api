using CandidateFlow.Api.Data;
using CandidateFlow.Api.Dtos;
using CandidateFlow.Api.Models;
using CandidateFlow.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<CandidateWorkflowService>();

builder.Services.AddDbContext<CandidateFlowDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("Default")
        ?? "Data Source=candidateflow.db";

    options.UseSqlite(connectionString);
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CandidateFlowDbContext>();
    db.Database.EnsureCreated();
    DbSeeder.Seed(db);
}

app.MapGet("/health", () => Results.Ok(new
{
    Status = "OK",
    Service = "CandidateFlow.Api",
    CheckedAtUtc = DateTime.UtcNow
}));

app.MapGet("/api/candidates", async (CandidateFlowDbContext db, string? stage, string? search) =>
{
    var query = db.Candidates
        .AsNoTracking()
        .Include(candidate => candidate.Comments)
        .AsQueryable();

    if (!string.IsNullOrWhiteSpace(stage))
    {
        if (!Enum.TryParse<CandidateStage>(stage, ignoreCase: true, out var parsedStage))
        {
            return Results.BadRequest(new
            {
                Error = "Unknown stage",
                AllowedStages = Enum.GetNames(typeof(CandidateStage))
            });
        }

        query = query.Where(candidate => candidate.Stage == parsedStage);
    }

    if (!string.IsNullOrWhiteSpace(search))
    {
        var normalizedSearch = search.Trim().ToLower();

        query = query.Where(candidate =>
            candidate.FullName.ToLower().Contains(normalizedSearch) ||
            candidate.Email.ToLower().Contains(normalizedSearch) ||
            (candidate.Telegram != null && candidate.Telegram.ToLower().Contains(normalizedSearch)) ||
            (candidate.Vacancy != null && candidate.Vacancy.ToLower().Contains(normalizedSearch)));
    }

    var candidates = await query
        .OrderByDescending(candidate => candidate.UpdatedAtUtc)
        .ToListAsync();

    return Results.Ok(candidates.Select(ToResponse));
});

app.MapGet("/api/candidates/{id:int}", async (int id, CandidateFlowDbContext db) =>
{
    var candidate = await db.Candidates
        .AsNoTracking()
        .Include(candidate => candidate.Comments)
        .FirstOrDefaultAsync(candidate => candidate.Id == id);

    return candidate is null
        ? Results.NotFound(new { Error = "Candidate not found" })
        : Results.Ok(ToResponse(candidate));
});

app.MapPost("/api/candidates", async (CreateCandidateRequest request, CandidateFlowDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.FullName))
    {
        return Results.BadRequest(new { Error = "FullName is required" });
    }

    if (string.IsNullOrWhiteSpace(request.Email))
    {
        return Results.BadRequest(new { Error = "Email is required" });
    }

    var email = request.Email.Trim().ToLowerInvariant();

    var alreadyExists = await db.Candidates.AnyAsync(candidate => candidate.Email == email);
    if (alreadyExists)
    {
        return Results.Conflict(new { Error = "Candidate with this email already exists" });
    }

    var now = DateTime.UtcNow;
    var candidate = new Candidate
    {
        FullName = request.FullName.Trim(),
        Email = email,
        Telegram = NormalizeOptionalText(request.Telegram),
        Vacancy = NormalizeOptionalText(request.Vacancy),
        Stage = CandidateStage.Applied,
        CreatedAtUtc = now,
        UpdatedAtUtc = now
    };

    db.Candidates.Add(candidate);
    await db.SaveChangesAsync();

    return Results.Created($"/api/candidates/{candidate.Id}", ToResponse(candidate));
});

app.MapPut("/api/candidates/{id:int}/stage", async (
    int id,
    MoveStageRequest request,
    CandidateFlowDbContext db,
    CandidateWorkflowService workflow) =>
{
    var candidate = await db.Candidates
        .Include(candidate => candidate.Comments)
        .FirstOrDefaultAsync(candidate => candidate.Id == id);

    if (candidate is null)
    {
        return Results.NotFound(new { Error = "Candidate not found" });
    }

    if (!workflow.CanMove(candidate.Stage, request.Stage))
    {
        return Results.BadRequest(new
        {
            Error = "Stage transition is not allowed",
            CurrentStage = candidate.Stage,
            RequestedStage = request.Stage,
            AvailableNextStages = workflow.GetAvailableNextStages(candidate.Stage)
        });
    }

    candidate.Stage = request.Stage;
    candidate.UpdatedAtUtc = DateTime.UtcNow;

    if (!string.IsNullOrWhiteSpace(request.Comment))
    {
        candidate.Comments.Add(new CandidateComment
        {
            Text = request.Comment.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        });
    }

    await db.SaveChangesAsync();

    return Results.Ok(ToResponse(candidate));
});

app.MapPost("/api/candidates/{id:int}/comments", async (int id, AddCommentRequest request, CandidateFlowDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(request.Text))
    {
        return Results.BadRequest(new { Error = "Comment text is required" });
    }

    var candidate = await db.Candidates
        .Include(candidate => candidate.Comments)
        .FirstOrDefaultAsync(candidate => candidate.Id == id);

    if (candidate is null)
    {
        return Results.NotFound(new { Error = "Candidate not found" });
    }

    candidate.Comments.Add(new CandidateComment
    {
        Text = request.Text.Trim(),
        CreatedAtUtc = DateTime.UtcNow
    });

    candidate.UpdatedAtUtc = DateTime.UtcNow;

    await db.SaveChangesAsync();

    return Results.Ok(ToResponse(candidate));
});

app.MapGet("/api/stats", async (CandidateFlowDbContext db) =>
{
    var total = await db.Candidates.CountAsync();

    var byStage = await db.Candidates
        .AsNoTracking()
        .GroupBy(candidate => candidate.Stage)
        .Select(group => new StageStatsResponse(group.Key, group.Count()))
        .OrderBy(item => item.Stage)
        .ToListAsync();

    return Results.Ok(new CandidateStatsResponse(total, byStage));
});

app.Run();

static CandidateResponse ToResponse(Candidate candidate)
{
    var comments = candidate.Comments
        .OrderByDescending(comment => comment.CreatedAtUtc)
        .Select(comment => new CandidateCommentResponse(
            comment.Id,
            comment.Text,
            comment.CreatedAtUtc))
        .ToList();

    return new CandidateResponse(
        candidate.Id,
        candidate.FullName,
        candidate.Email,
        candidate.Telegram,
        candidate.Vacancy,
        candidate.Stage,
        candidate.CreatedAtUtc,
        candidate.UpdatedAtUtc,
        comments);
}

static string? NormalizeOptionalText(string? value)
{
    return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

public partial class Program
{
}
