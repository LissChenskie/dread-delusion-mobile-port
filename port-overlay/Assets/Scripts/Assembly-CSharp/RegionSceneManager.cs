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

		public float Progress => op != null ? op.progress : 0f;

		// Возвращает true, если действительно начата загрузка (для OnRegionChanged).
		public bool Load()
		{
			// AUDIT-019: запрос на загрузку гасится, когда регион уже загружен/грузится (раньше флаг висел
			// вечно и ProcessPending дёргал Load()+OnRegionChanged каждый кадр).
			if (state == RegionLoadingState.Loaded || state == RegionLoadingState.Loading)
			{
				needsLoading = false;
				return false;
			}
			// Идёт выгрузка: общий op перезаписывать нельзя — повторим на следующем кадре.
			if (state == RegionLoadingState.Unloading)
			{
				return false;
			}
			string sceneName = RegionSceneLoader.SceneFromMasterRegion(region);
			if (string.IsNullOrEmpty(sceneName))
			{
				Debug.LogWarning($"[RegionMgr] no scene for region {region}");
				needsLoading = false;
				return false;
			}
			state = RegionLoadingState.Loading;
			needsLoading = false;
			Debug.Log($"[RegionMgr] loading '{sceneName}' for {region}");
			op = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
			if (op == null)
			{
				state = RegionLoadingState.Unloaded;
				return false;
			}
			op.completed += _ => SceneLoaded(SceneManager.GetSceneByName(sceneName), LoadSceneMode.Additive);
			return true;
		}

		public bool Unload()
		{
			// AUDIT-019: запрос на выгрузку во время загрузки раньше терялся (регион оставался загруженным
			// навсегда). Теперь флаг сохраняется и выгрузка выполнится, когда загрузка завершится.
			if (state == RegionLoadingState.Loading)
			{
				return false;
			}
			if (state != RegionLoadingState.Loaded)
			{
				needsUnloading = false;
				return false;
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
				return false;
			}
			return true;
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

	// ISIL .ctor: обе загрузки разрешены с самого начала.
	private bool allowLoading = true;

	private bool allowUnloading = true;

	private bool initialLoadComplete;

	private int firstUpdateCountdown;

	private DreadMasterRegions exceptionallyAllowedRegion;

	// Порт: строка состояния региона для экрана загрузки.
	public string DebugStatus(DreadMasterRegions region)
	{
		var r = regions != null ? regions.Find(x => x.region == region) : null;
		if (r == null)
		{
			return "не запрошен";
		}
		return r.state + " " + (int)(r.Progress * 100f) + "%" + (IsLoadingAllowed(region) ? "" : " (загрузка запрещена)");
	}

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
		// AUDIT-019: регионы в процессе загрузки/выгрузки не забываем (иначе сцена остаётся в памяти
		// без владельца): для Loading ставим отложенную выгрузку, завершённые удаляем из списка.
		foreach (var r in regions)
		{
			r.needsLoading = false;
			if (r.state == RegionLoadingState.Loaded)
			{
				r.Unload();
			}
			else if (r.state == RegionLoadingState.Loading)
			{
				r.needsUnloading = true;
			}
		}
		regions.RemoveAll(r => r.state == RegionLoadingState.Unloaded);
	}

	private void OnEnable()
	{
		EnsureRegions();
		firstUpdateCountdown = 30;
		Debug.Log("[RegionMgr] OnEnable");
	}

	private void OnRegionChanged()
	{
	var currentRegion = DelusionRegions.Instance.currentMasterRegion;
	UnityEngine.Debug.Log(string.Format("changed region to {0}", currentRegion));
	var scene = regions.Find(s => s.region == currentRegion);
	if (scene == null && currentRegion != 0)
	{
		scene = new RegionScene();
		scene.region = currentRegion;
		regions.Add(scene);
	}
	if (currentRegion != 0)
	{
		if (scene.state == RegionLoadingState.Unloaded || scene.state == RegionLoadingState.Unloading) scene.needsLoading = true;
		else scene.needsUnloading = false;
	}
	foreach (var s in regions)
	{
		if (s.region == currentRegion) continue;
		if (s.state == RegionLoadingState.Loaded || s.state == RegionLoadingState.Loading) s.needsUnloading = true;
		else s.needsLoading = false;
	}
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

	// ISIL: OnRegionChanged — обработчик события DelusionRegions.OnAnyRegionChange и из Update после Load/Unload НЕ вызывается.
	// Прямой вызов здесь при currentMasterRegion=None сразу помечал загружаемый регион на выгрузку (игрок оставался в пустом небе).
	private void ProcessPending()
	{
		EnsureRegions();
		foreach (var r in regions)
		{
			if (r.needsLoading && IsLoadingAllowed(r.region))
			{
				r.Load();
			}
			else if (r.needsUnloading && allowUnloading)
			{
				r.Unload();
			}
		}
	}
}
