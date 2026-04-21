using TruncatedConeCalculator;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

// POST /api/calculate
// Body: { "bottomRadius": number, "topRadius": number, "height": number, "unit": "cm" }
// Returns: volume, slant height, lateral area, total surface area
app.MapPost("/api/calculate", (ConeRequest req) =>
{
    var error = VolumeCalculator.Validate(req);
    if (error is not null)
    {
        return Results.BadRequest(new { error });
    }

    var result = VolumeCalculator.Compute(req);
    return Results.Ok(result);
});

app.Run();
