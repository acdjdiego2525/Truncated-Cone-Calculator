using System.Text.Json.Serialization;

namespace TruncatedConeCalculator;

/// <summary>
/// Pure math helpers for a truncated cone (frustum of a cone).
///
/// A truncated cone is what you get when you slice the top off a right
/// circular cone with a plane parallel to its base.  It has two circular
/// faces of different sizes (radii R and r) connected by a slanted side
/// of perpendicular height h.
/// </summary>
public static class VolumeCalculator
{
    /// <summary>
    /// V = (1/3) * PI * h * (R^2 + R*r + r^2)
    /// </summary>
    public static double Volume(double bottomRadius, double topRadius, double height)
    {
        double R = bottomRadius;
        double r = topRadius;
        return (1.0 / 3.0) * Math.PI * height * (R * R + R * r + r * r);
    }

    /// <summary>
    /// s = sqrt(h^2 + (R - r)^2)
    /// </summary>
    public static double SlantHeight(double bottomRadius, double topRadius, double height)
    {
        double diff = bottomRadius - topRadius;
        return Math.Sqrt(height * height + diff * diff);
    }

    /// <summary>
    /// A_lateral = PI * (R + r) * s
    /// </summary>
    public static double LateralArea(double bottomRadius, double topRadius, double height)
    {
        double s = SlantHeight(bottomRadius, topRadius, height);
        return Math.PI * (bottomRadius + topRadius) * s;
    }

    /// <summary>
    /// A_total = A_lateral + PI*R^2 + PI*r^2
    /// </summary>
    public static double TotalSurfaceArea(double bottomRadius, double topRadius, double height)
    {
        double lateral = LateralArea(bottomRadius, topRadius, height);
        double topCap = Math.PI * topRadius * topRadius;
        double bottomCap = Math.PI * bottomRadius * bottomRadius;
        return lateral + topCap + bottomCap;
    }

    /// <summary>
    /// Computes everything at once for the API response.
    /// </summary>
    public static ConeResponse Compute(ConeRequest req)
    {
        double volume = Volume(req.BottomRadius, req.TopRadius, req.Height);
        double slant = SlantHeight(req.BottomRadius, req.TopRadius, req.Height);
        double lateral = LateralArea(req.BottomRadius, req.TopRadius, req.Height);
        double total = TotalSurfaceArea(req.BottomRadius, req.TopRadius, req.Height);

        return new ConeResponse(
            Volume: Math.Round(volume, 4),
            SlantHeight: Math.Round(slant, 4),
            LateralArea: Math.Round(lateral, 4),
            TotalSurfaceArea: Math.Round(total, 4),
            Unit: string.IsNullOrWhiteSpace(req.Unit) ? "units" : req.Unit!
        );
    }

    /// <summary>
    /// Returns null when the request is valid, otherwise a human-readable
    /// error message that the API will return as a 400 Bad Request.
    /// </summary>
    public static string? Validate(ConeRequest req)
    {
        if (req.BottomRadius <= 0 || req.Height <= 0)
            return "Bottom radius and height must be greater than zero.";
        if (req.TopRadius < 0)
            return "Top radius must not be negative.";
        if (req.TopRadius > req.BottomRadius)
            return "Top radius cannot be larger than bottom radius for a truncated cone.";
        return null;
    }
}

public record ConeRequest(
    [property: JsonPropertyName("bottomRadius")] double BottomRadius,
    [property: JsonPropertyName("topRadius")]    double TopRadius,
    [property: JsonPropertyName("height")]       double Height,
    [property: JsonPropertyName("unit")]         string? Unit
);

public record ConeResponse(
    double Volume,
    double SlantHeight,
    double LateralArea,
    double TotalSurfaceArea,
    string Unit
);
