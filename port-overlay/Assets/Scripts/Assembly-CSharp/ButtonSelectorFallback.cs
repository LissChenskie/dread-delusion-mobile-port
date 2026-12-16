using UnityEngine;

public class ButtonSelectorFallback : MonoBehaviour
{
	public bool isMenuButton;

	public bool isConfirmButton;

	public GameObject buttonToWatch;

	public GameObject lastSelectedGameObject;

	private void Start()
	{
	DelusionInput.Instance.GamepadDirectionsMoved += SelectMe;
	DelusionGUI.Instance.OnGUIChange += GUIChanged;
	}

	private void OnEnable()
	{
	DelusionInput.Instance.GamepadDirectionsMoved += SelectMe;
	DelusionGUI.Instance.OnGUIChange += GUIChanged;
	}

	private void OnDisable()
	{
	if (DelusionInput.Instance != null)
	{
		DelusionInput.Instance.GamepadDirectionsMoved -= SelectMe;
	}
	if (DelusionGUI.Instance != null)
	{
		DelusionGUI.Instance.OnGUIChange -= GUIChanged;
	}
	}

	private void Update()
	{
		var es = UnityEngine.EventSystems.EventSystem.current;
				if (es == null)
				{
					return;
				}
				var selected = es.currentSelectedGameObject;
				if (selected == null && buttonToWatch != null && buttonToWatch.activeInHierarchy)
				{
					SelectMe();
				}
				else if (selected != null && isMenuButton && !selected.activeInHierarchy)
				{
					es.SetSelectedGameObject(gameObject);
				}
	}

	private void GUIChanged()
	{
		if (lastSelectedGameObject != null && lastSelectedGameObject.activeInHierarchy)
				{
					var es = UnityEngine.EventSystems.EventSystem.current;
					if (es != null && es.currentSelectedGameObject == null)
					{
						es.SetSelectedGameObject(lastSelectedGameObject);
					}
				}
				else
				{
					SelectMe();
				}
	}

	private void SelectMe()
	{
		if (!gameObject.activeInHierarchy)
				{
					return;
				}
				var es = UnityEngine.EventSystems.EventSystem.current;
				if (es != null)
				{
					es.SetSelectedGameObject(gameObject);
					lastSelectedGameObject = gameObject;
				}
	}
}
