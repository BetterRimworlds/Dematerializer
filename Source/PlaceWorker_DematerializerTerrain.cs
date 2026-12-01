/*
 * This file is part of Dematerializer, a Better Rimworlds Project.
 *
 * Copyright © 2024-2025 Theodore R. Smith
 * Author: Theodore R. Smith <hopeseekr@gmail.com>
 *   GPG Fingerprint: D8EA 6E4D 5952 159D 7759  2BB4 EEB6 CE72 F441 EC41
 *   https://github.com/BetterRimworlds/Dematerializer
 *
 * This file is licensed under the Creative Commons No-Derivations v4.0 License.
 * Most rights are reserved.
 */

using Verse;

namespace BetterRimworlds.Dematerializer;

class PlaceWorker_DematerializerTerrain : PlaceWorker
{
    public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
    {
        TerrainAffordanceDef heavy = DefDatabase<TerrainAffordanceDef>.GetNamed("Heavy");
        TerrainAffordanceDef shallowWater = DefDatabase<TerrainAffordanceDef>.GetNamed("ShallowWater");

        foreach (IntVec3 cell in GenAdj.OccupiedRect(loc, rot, checkingDef.Size))
        {
            TerrainDef terrain = map.terrainGrid.TerrainAt(cell);
            if (!terrain.affordances.Contains(heavy) && !terrain.affordances.Contains(shallowWater))
            {
                return "The Dematerializer must be built on solid ground or shallow water.";
            }
        }

        return true;
    }
}
