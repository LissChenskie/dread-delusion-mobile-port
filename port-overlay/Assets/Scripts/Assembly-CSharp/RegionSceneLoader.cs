using UnityEngine;

// Порт: маппинг регион -> имя сцены (сцены лежат как REGION_<MasterRegion>).
public class RegionSceneLoader : MonoBehaviour
{
	public static string SceneFromMasterRegion(DreadMasterRegions region)
	{
		switch (region)
		{
			case DreadMasterRegions.None:
				return null;
			case DreadMasterRegions.VelaShip:
				return "REGION_Cradle";
			case DreadMasterRegions.MinesClockwork:
			case DreadMasterRegions.DungeonClockwork:
				return "REGION_Clockwork";
			case DreadMasterRegions.CombatTestQuestionMark:
			case DreadMasterRegions.CombatTestFortress:
				return "DelusionCombatTest";
			default:
				return "REGION_" + region.ToString();
		}
	}

	public static string SceneFromSubRegion(DreadSubRegions region)
	{
		switch (region)
		{
			case DreadSubRegions.HallowTown:
			case DreadSubRegions.HallowCastle:
			case DreadSubRegions.PaeguthRuins:
				return "REGION_Hallowshire";
			case DreadSubRegions.EndlessTown:
			case DreadSubRegions.EndlessExIsle:
				return "REGION_Endless";
			case DreadSubRegions.ClockworkTown:
			case DreadSubRegions.ClockworkRuins:
			case DreadSubRegions.ClockworkCorrupt:
				return "REGION_Clockwork";
			case DreadSubRegions.Pwyll_Tutorial:
			case DreadSubRegions.Pwyll_BlindingLight:
			case DreadSubRegions.Pwyll_Town:
				return "REGION_WikkanIsle";
			case DreadSubRegions.UnderlandsCity:
				return "REGION_Underlands";
			case DreadSubRegions.UnderlandsCradle:
			case DreadSubRegions.DuchessIsland:
				return "REGION_Cradle";
			case DreadSubRegions.Creature_Town:
			case DreadSubRegions.Creature_Intestines:
				return "REGION_CreatureIsland";
			case DreadSubRegions.EmberianHideout:
				return "REGION_DungeonEmberian";
			case DreadSubRegions.endgame_GodWarMech:
				return "REGION_GodWarIsland";
			case DreadSubRegions.CombatTestQuestionMark:
			case DreadSubRegions.CombatTestFortress:
				return "DelusionCombatTest";
			default:
				return null;
		}
	}
}
