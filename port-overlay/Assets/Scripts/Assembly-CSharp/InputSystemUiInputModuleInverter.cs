using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.UI;

public class InputSystemUiInputModuleInverter : MonoBehaviour
{
	[SerializeField]
	private List<InputSystemUIInputModule> inputSystemUiInputModules;

	private void Awake()
	{
		// FaithfulBoot: оригинальное меню/HUD управляются через UI-модуль Input System — не выключаем его
		// (при выключенных модулях у EventSystem «noModule» и кнопки не получают касаний).
		if (PortFlags.FaithfulBoot)
		{
			return;
		}
		if (inputSystemUiInputModules == null || inputSystemUiInputModules.Count == 0)
				{
					inputSystemUiInputModules = new System.Collections.Generic.List<UnityEngine.InputSystem.UI.InputSystemUIInputModule>(FindObjectsOfType<UnityEngine.InputSystem.UI.InputSystemUIInputModule>());
				}
				foreach (var module in inputSystemUiInputModules)
				{
					if (module != null)
					{
						module.enabled = false;
					}
				}
				UnityEngine.Debug.Log($"[InputSystemUiInputModuleInverter] disabled {inputSystemUiInputModules.Count} UI input modules (port uses DelusionInput)");
	}
}
