using UnityEngine;

public class AltStartAwkwardSpawnHack : MonoBehaviour
{
	private void OnEnable()
	{
		var save = DelusionSave.Instance;
				bool altStart = false;
				if (save != null && save.Facts != null)
				{
					save.Facts.GetFact("alternateStart", out altStart);
				}
				if (!altStart)
				{
					return;
				}
				var spawns = FindObjectOfType<SpawnPointManager>();
				var target = spawns != null ? spawns.GetAltStartSpawn() : null;
				if (target != null && PlayerMove.instance != null)
				{
					PortPositionStore.Teleport(PlayerMove.instance, target.position);
					UnityEngine.Debug.Log($"[AltStartAwkwardSpawnHack] '{name}': alt-start teleport applied");
				}
	}
}
