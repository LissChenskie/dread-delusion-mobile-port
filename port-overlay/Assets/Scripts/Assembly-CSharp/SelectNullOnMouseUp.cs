using UnityEngine;

public class SelectNullOnMouseUp : MonoBehaviour
{
	private void Update()
	{
		if (UnityEngine.Input.GetMouseButtonUp(0))
				{
					var es = UnityEngine.EventSystems.EventSystem.current;
					if (es != null)
					{
						es.SetSelectedGameObject(null);
					}
				}
	}
}
