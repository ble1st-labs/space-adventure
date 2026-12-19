namespace SpaceSim.Core.Model;

/// <summary>
/// Felsräumung (Nutzerentscheidung „Asteroiden im Weg entfernen statt Bau verhindern“): Felsen blockieren keine Bauplätze mehr, und beim
/// Anlegen einer Baustelle (oder Direktbau) werden die Asteroiden geräumt, die die neue Station berühren würden. Code aus, Standardwelt an;
/// aus ist die Welt bitgleich zu davor (Platzregel und Bau wie bisher).
/// </summary>
public sealed partial class EconomyRules
{
    /// <summary>Felsen blockieren keine Stationsplätze mehr (<see cref="Simulation.StationPlacement"/>), und beim Bau werden die Asteroiden im Weg geräumt (<see cref="Simulation.ConstructionRules.ClearRocks"/>).</summary>
    public bool RockClearing;
}
