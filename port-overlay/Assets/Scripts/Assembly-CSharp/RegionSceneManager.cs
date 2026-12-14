using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// Порт: минимальная аддитивная загрузка регионов поверх DelusionMain.
public class RegionSceneManager : MonoSingleton<RegionSceneManager>
{
	private enum RegionLoadingState
	{
		Unloaded = 0,
		Loading = 1,
		Loaded = 2,
		Unloading = 3
	}

	private class RegionScene
	{
		public DreadMasterRegions region;

		public Scene scene;

		public RegionLoadingState state;

		public bool needsLoading;

		public bool needsUnloading;

		private AsyncOperation op;

		public void Load()
		{
			if (state == RegionLoadingState.Loaded || state == RegionLoadingState.Loading)
			{
				// Иначе needsLoading залипает и ProcessPending спамит OnRegionChanged каждый кадр.
				needsLoading = false;
				return;
			}
			string sceneName = RegionSceneLoader.SceneFromMasterRegion(region);
			if (string.IsNullOrEmpty(sceneName))
			{
				Debug.LogWarning($"[RegionMgr] no scene for region {region}");
				needsLoading = false;
				return;
			}
			state = RegionLoadingState.Loading;
			needsLoading = false;
			Debug.Log($"[RegionMgr] loading '{sceneName}' for {region}");
			op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
			if (op == null)
			{
				state = RegionLoadingState.Unloaded;
				return;
			}
			op.completed += _ => SceneLoaded(SceneManager.GetSceneByName(sceneName), LoadSceneMode.Additive);
		}

		public void Unload()
		{
			if (state != RegionLoadingState.Loaded)
			{
				needsUnloading = false;
				return;
			}
			state = RegionLoadingState.Unloading;
			needsUnloading = false;
			Debug.Log($"[RegionMgr] unloading '{scene.name}'");
			op = SceneManager.UnloadSceneAsync(scene);
			if (op != null)
			{
				op.completed += _ => SceneUnloaded(scene);
			}
			else
			{
				// AUDIT-019: без этого регион навсегда залипал в Unloading.
				state = RegionLoadingState.Unloaded;
			}
		}

		private void SceneUnloaded(Scene s)
		{
			state = RegionLoadingState.Unloaded;
			scene = default;
			Debug.Log($"[RegionMgr] unloaded '{s.name}'");
			// AUDIT-022: выгрузка сцены не освобождает ассеты сама.
			Resources.UnloadUnusedAssets();
		}

		private void SceneLoaded(Scene s, LoadSceneMode mode)
		{
			scene = s;
			state = RegionLoadingState.Loaded;
			Debug.Log($"[RegionMgr] loaded '{s.name}' for {region}");
		}
	}

	private List<RegionScene> regions;

	private bool allowLoading;

	private bool allowUnloading;

	private bool initialLoadComplete;

	private int firstUpdateCountdown;

	private DreadMasterRegions exceptionallyAllowedRegion;

	public bool IsLoadingOrUnloading()
	{
		return regions != null && regions.Any(r => r.state == RegionLoadingState.Loading || r.state == RegionLoadingState.Unloading);
	}

	public void AllowLoadingRegions(bool v)
	{
		allowLoading = v;
		allowUnloading = v;
		if (v)
		{
			ProcessPending();
		}
	}

	public void AllowLoadingRegions(bool load, bool unload)
	{
		allowLoading = load;
		allowUnloading = unload;
		if (load)
		{
			ProcessPending();
		}
	}

	public void DisallowLoadingExcept(DreadMasterRegions region)
	{
		exceptionallyAllowedRegion = region;
		allowLoading = false;
	}

	public bool IsLoadingAllowed(DreadMasterRegions region)
	{
		return allowLoading || exceptionallyAllowedRegion == region;
	}

	public bool IsLoadingAllowed()
	{
		return allowLoading;
	}

	public bool IsUnloadingAllowed()
	{
		return allowUnloading;
	}

	public void ResetRegions()
	{
		EnsureRegions();
		foreach (var r in regions)
		{
			if (r.state == RegionLoadingState.Loaded)
			{
				r.Unload();
			}
		}
		regions.Clear();
	}

	private void OnEnable()
	{
		EnsureRegions();
		firstUpdateCountdown = 30;
		Debug.Log("[RegionMgr] OnEnable");
	}

	private void OnRegionChanged()
	{
		Debug.Log("[RegionMgr] OnRegionChanged");
	}

	public bool IsInitialLoadDone()
	{
		return initialLoadComplete;
	}

	private void Update()
	{
		if (!initialLoadComplete)
		{
			if (firstUpdateCountdown > 0)
			{
				firstUpdateCountdown--;
			}
			else
			{
				initialLoadComplete = true;
			}
		}
		ProcessPending();
	}

	// Порт-добавка: явная загрузка региона (оригинал дёргал это через DelusionManager/Regions).
	public void LoadRegion(DreadMasterRegions region)
	{
		var entry = FindOrCreate(region);
		entry.needsLoading = true;
		entry.needsUnloading = false;
		ProcessPending();
	}

	public void UnloadRegion(DreadMasterRegions region)
	{
		var entry = FindOrCreate(region);
		entry.needsUnloading = true;
		entry.needsLoading = false;
		ProcessPending();
	}

	private RegionScene FindOrCreate(DreadMasterRegions region)
	{
		EnsureRegions();
		foreach (var r in regions)
		{
			if (r.region == region)
			{
				return r;
			}
		}
		var created = new RegionScene { region = region, state = RegionLoadingState.Unloaded };
		regions.Add(created);
		return created;
	}

	private void EnsureRegions()
	{
		if (regions == null)
		{
			regions = new List<RegionScene>();
		}
	}

	private void ProcessPending()
	{
		EnsureRegions();
		foreach (var r in regions)
		{
			if (r.needsLoading && IsLoadingAllowed(r.region))
			{
				r.Load();
				OnRegionChanged();
			}
			else if (r.needsUnloading && allowUnloading)
			{
				r.Unload();
				OnRegionChanged();
			}
		}
	}
}
