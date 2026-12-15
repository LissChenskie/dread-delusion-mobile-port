using UnityEngine;

public class LibraryBookPanel : MonoBehaviour
{
	public LibraryBook[] bookButtons;

	private GameObject bookButtonToSelect;

	private void OnEnable()
	{
		RefreshAllBookButtons();
	}

	public void RefreshAllBookButtons()
	{
		bookButtonToSelect = null;
				if (bookButtons == null)
				{
					return;
				}
				foreach (var book in bookButtons)
				{
					if (book == null)
					{
						continue;
					}
					book.RefreshBookData();
					if (bookButtonToSelect == null && book.bookUIBtn != null && book.gameObject.activeInHierarchy)
					{
						bookButtonToSelect = book.bookUIBtn.gameObject;
					}
				}
	}

	private void LateUpdate()
	{
		var es = UnityEngine.EventSystems.EventSystem.current;
				if (es != null && es.currentSelectedGameObject == null && bookButtonToSelect != null && bookButtonToSelect.activeInHierarchy)
				{
					es.SetSelectedGameObject(bookButtonToSelect);
				}
	}
}
