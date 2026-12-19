namespace SpaceSim.Core.Content;

/// <summary>
/// Spannen der Sektor-Maßstäbe (Runde „Sektoren größer“, Spanne 6–16 nach Nutzerentscheidung, ≈ ×1,5 zur Spanne 4–11): jeder Sektor hat einen
/// eigenen, festen Maßstab. Standardwelt: die Werte der Spanne 4–11 einmal ausgewürfelt (Python <c>random.Random(4411).uniform(4, 11)</c>, eine
/// Nachkommastelle, in Sektorreihenfolge), dann ×1,5 und als Zahl in default-world.json geschrieben. Zufallsuniversum: je Welt neu aus dem Seed,
/// gleiche Spanne.
/// </summary>
public static class SectorScales
{
    /// <summary>Untere Grenze der Spanne (Standardwelt: 6,3–15,6).</summary>
    public const float Min = 6f;
    /// <summary>Obere Grenze der Spanne.</summary>
    public const float Max2 = 16f;
    /// <summary>Sprungsektoren ohne Tore des Zufallsuniversums (klein: nur Sprungantrieb erreicht sie).</summary>
    public const float JumpMin = 6f, JumpMax = 12f;
    /// <summary>Harte Grenze der Inhaltsprüfung (<c>sectors[].scale</c>).</summary>
    public const float Max = 20f;
}
