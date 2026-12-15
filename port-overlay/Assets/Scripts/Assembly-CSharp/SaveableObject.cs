using System.Collections.Generic;
using UnityEngine;

[ExecuteAlways]
public class SaveableObject : MonoBehaviour
{
	[SerializeField]
	private string uniqueIdentifier;

	private static Dictionary<string, SaveableObject> globalLookup;

	private int lastLoadFrame;

	private int loadedTimes;

	public bool writeToDebugLog;

	public string GetUniqueIdentifier()
	{
		if (string.IsNullOrEmpty(uniqueIdentifier))
				{
					uniqueIdentifier = BuildFallbackId();
				}
				return uniqueIdentifier;
	}

	public object CaptureState()
	{
		var saveables = GetComponents<ISaveable>();
				if (saveables != null)
				{
					foreach (var saveable in saveables)
					{
						if (saveable != null && !ReferenceEquals(saveable, this))
						{
							try
							{
								object state = saveable.CaptureState();
								if (state != null)
								{
									return state;
								}
							}
							catch (System.Exception ex)
							{
								UnityEngine.Debug.LogWarning($"[SaveableObject] '{name}' CaptureState failed: {ex.Message}");
							}
						}
					}
				}
				return null;
	}

	private void OnEnable()
	{
		if (globalLookup == null)
				{
					globalLookup = new Dictionary<string, SaveableObject>();
				}
				string id = GetUniqueIdentifier();
				if (!IsUnique(id))
				{
					string original = id;
					int suffix = 1;
					while (!IsUnique(id))
					{
						id = original + "_" + suffix;
						suffix++;
					}
					uniqueIdentifier = id;
					UnityEngine.Debug.LogWarning($"[SaveableObject] '{name}': duplicate id '{original}' reassigned to '{id}'");
				}
				globalLookup[id] = this;
				if (writeToDebugLog)
				{
					UnityEngine.Debug.Log($"[SaveableObject] registered '{id}' on '{name}'");
				}
	}

	public void RestoreState(object state)
	{
		if (lastLoadFrame == Time.frameCount && loadedTimes > 0)
				{
					return;
				}
				lastLoadFrame = Time.frameCount;
				loadedTimes++;
				var saveables = GetComponents<ISaveable>();
				if (saveables == null)
				{
					return;
				}
				foreach (var saveable in saveables)
				{
					if (saveable != null && !ReferenceEquals(saveable, this))
					{
						try
						{
							saveable.RestoreState(state);
						}
						catch (System.Exception ex)
						{
							UnityEngine.Debug.LogWarning($"[SaveableObject] '{name}' RestoreState failed: {ex.Message}");
						}
					}
				}
	}

	public void RestoreIndividualState(string uniqueID)
	{
		if (string.IsNullOrEmpty(uniqueID))
				{
					return;
				}
				var save = DelusionSave.Instance;
				var loadedState = save != null ? save.GetLoadedState() : null;
				if (loadedState != null && loadedState.TryGetValue(uniqueID, out object state))
				{
					RestoreState(state);
					return;
				}
				if (globalLookup != null && globalLookup.TryGetValue(uniqueID, out var other) && other != null && other != this)
				{
					RestoreState(other.CaptureState());
				}
	}

	private bool IsUnique(string stringID)
	{
		if (string.IsNullOrEmpty(stringID))
				{
					return false;
				}
				if (globalLookup == null)
				{
					return true;
				}
				return !globalLookup.TryGetValue(stringID, out var existing) || existing == this || existing == null;
	}
	public static System.Collections.Generic.IReadOnlyDictionary<string, SaveableObject> GlobalLookup => globalLookup;

	public static SaveableObject FindById(string uniqueID)
	{
		if (string.IsNullOrEmpty(uniqueID) || globalLookup == null)
		{
			return null;
		}
		return globalLookup.TryGetValue(uniqueID, out var found) ? found : null;
	}

	private string BuildFallbackId()
	{
		string path = name;
		var parent = transform.parent;
		int depth = 0;
		while (parent != null && depth < 6)
		{
			path = parent.name + "/" + path;
			parent = parent.parent;
			depth++;
		}
		string sceneName = gameObject.scene.IsValid() ? gameObject.scene.name : "scene";
		return sceneName + ":" + path + ":" + GetInstanceID();
	}
}
