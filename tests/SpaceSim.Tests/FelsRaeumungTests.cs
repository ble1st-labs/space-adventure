using SpaceSim.Core.Content;
using SpaceSim.Core.Events;
using SpaceSim.Core.Model;
using SpaceSim.Core.Simulation;

namespace SpaceSim.Tests;

/// <summary>
/// Felsräumung (Nutzerentscheidung „Asteroiden im Weg entfernen statt Bau verhindern“, Regel <see cref="EconomyRules.RockClearing"/>,
/// Standardwelt an): Felsen blockieren keine Stationsplätze mehr (<see cref="StationPlacement"/>), und beim Anlegen einer Baustelle
/// (<see cref="ConstructionRules.StartSite"/>, KI und Spieler) werden die Asteroiden geräumt, die die neue Station berühren würden.
/// </summary>
public class FelsRaeumungTests
{
    /// <summary>Zurücknehmen für ältere, auf das alte Verhalten (Fels blockiert den Platz) kalibrierte Tests.</summary>
    internal static void RevertFelsRaeumung(WorldDef def)
    {
        def.Rules ??= new EconomyRules();
        def.Rules.RockClearing = false;
    }

    static Universe World(bool rockClearing = true)
    {
        var def = TestWorlds.Def(fuel: false, research: false);
        def.Rules!.RockClearing = rockClearing;
        return WorldBuilder.Build(def, 3);
    }

    static Asteroid Rock(Universe u, Sector sec, Vec2 pos, string classKey = "")
    {
        var rock = new Asteroid { Id = u.NewAsteroidId(), Position = pos, BaseRadius = 4f, ClassKey = classKey };
        if (classKey.Length > 0) rock.Ore = rock.MaxOre = 100f;
        sec.Asteroids.Add(rock);
        return rock;
    }

    /// <summary>Ein Fels, der weit von Feldern, Toren und Stationen liegt (nach dem Vorbild der Platzregel-Prüfung der eigenen Stationen).</summary>
    static Asteroid? LoneRock(Universe u, Sector sec) =>
        sec.Asteroids.FirstOrDefault(a => sec.Fields.All(f => Vec2.Distance(f.Position, a.Position) > 60f)
            && sec.Gates.All(g => Vec2.Distance(u.Gates[g].Position, a.Position) > 60f)
            && sec.Stations.All(s => Vec2.Distance(u.Stations[s].Position, a.Position) > 60f));

    [Fact]
    public void Platzregel_FelsBlocktNurOhneDieRegel()
    {
        var u = World();
        var sec = u.Sectors.Values.First();
        var rock = LoneRock(u, sec);
        if (rock is null) return;   // Welten ohne einen einsamen Fels: nichts zu prüfen
        Assert.Equal(PlacementBlock.None, StationPlacement.Check(u, sec, rock.Position, 5f).Block);   // Regel an: der Fels hält den Platz nicht mehr frei
        u.Rules.RockClearing = false;
        Assert.Equal(PlacementBlock.Rock, StationPlacement.Check(u, sec, rock.Position, 5f).Block);   // Regel aus: wie bisher
    }

    [Fact]
    public void Baustelle_RaeumtDieFelsenImWeg_UndMeldetJeden()
    {
        var u = World();
        var sec = u.Sectors.Values.First();
        var spot = StationLifecycleSystem.FindFreeSpot(u, sec, 15f)!.Value;
        var inTheWay = Rock(u, sec, spot);   // erzloser Fels genau auf dem Platz
        var minable = Rock(u, sec, spot + new Vec2(10f, 0f), sec.Fields.Count > 0 ? sec.Fields[0].ClassKey : "");   // erzführender Fels am Rand (Radius 4 + 6 < 15)
        var far = Rock(u, sec, spot + new Vec2(500f, 500f));   // weit weg: bleibt
        int depleted = 0;
        u.Events.Raised += e => { if (e is AsteroidDepleted d && d.Sector == sec.Id) depleted++; };

        var type = u.StationTypes["farm"];
        Assert.True(StationPlacement.Check(u, sec, spot, type.Radius).Ok);   // trotz Fels frei (Regel an)
        var site = ConstructionRules.StartSite(u, type, sec.Id, spot, sec.Owner, type.BuildCost, null, null);

        Assert.DoesNotContain(inTheWay, sec.Asteroids);
        Assert.DoesNotContain(minable, sec.Asteroids);
        Assert.Contains(far, sec.Asteroids);
        Assert.Equal(2, depleted);
        Assert.True(site.IsBuildSite);
    }

    [Fact]
    public void Baustelle_OhneDieRegel_BlocktDerFelsWieBisher()
    {
        var u = World(rockClearing: false);
        var sec = u.Sectors.Values.First();
        var spot = StationLifecycleSystem.FindFreeSpot(u, sec, 15f)!.Value;
        var rock = Rock(u, sec, spot);
        Assert.Equal(PlacementBlock.Rock, StationPlacement.Check(u, sec, spot, 15f).Block);
        ConstructionRules.StartSite(u, u.StationTypes["farm"], sec.Id, spot, sec.Owner, u.StationTypes["farm"].BuildCost, null, null);
        Assert.Contains(rock, sec.Asteroids);   // Regel aus: der Fels bleibt (Rücknahmekette der älteren Tests)
    }

    [Fact]
    public void Direktbau_OhneBaustelle_RaeumtDieFelsenImWeg()
    {
        // Codacy-Fund am PR: jeder Direktbau (Sitz, Vorposten, Banditen, Werft-Rettung …) muss denselben Weg räumen wie die Baustelle
        var u = World();
        var sec = u.Sectors.Values.First();
        var spot = StationLifecycleSystem.FindFreeSpot(u, sec, 15f)!.Value;
        var rock = Rock(u, sec, spot);
        FirmSeats.Build(u, sec.Owner, u.StationTypes["office"], sec, spot, 0f);
        Assert.DoesNotContain(rock, sec.Asteroids);

        var off = World(rockClearing: false);
        var offSec = off.Sectors.Values.First();
        var offSpot = StationLifecycleSystem.FindFreeSpot(off, offSec, 15f)!.Value;
        var offRock = Rock(off, offSec, offSpot);
        FirmSeats.Build(off, offSec.Owner, off.StationTypes["office"], offSec, offSpot, 0f);
        Assert.Contains(offRock, offSec.Asteroids);
    }
}
