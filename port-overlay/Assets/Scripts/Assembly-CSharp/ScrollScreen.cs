using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScrollScreen : MonoBehaviour
{
	public GameObject[] buttons;

	public List<string> testList;

	public List<string> currentPageList;

	public GameObject scrollUp;

	public GameObject scrollDown;

	public GameObject scrollBarObject;

	private Scrollbar scrollbar;

	public GameObject scrollBarFakeObject;

	private Scrollbar scrollbarFake;

	[Header("Variables")]
	public int buttonSize;

	private int numberOfPages;

	public int currentPage;

	public float minScrollBarPos;

	public float maxScrollBarPos;

	private void Start()
	{
		if (scrollBarObject != null) scrollbar = scrollBarObject.GetComponent<Scrollbar>();
				if (scrollBarFakeObject != null) scrollbarFake = scrollBarFakeObject.GetComponent<Scrollbar>();
				currentPage = 0;
				RefreshScroll();
	}

	public void ActivateScrollScreen()
	{
		gameObject.SetActive(true);
				RefreshScroll();
	}

	private int CalculateTotalPages()
	{
		int perPage = buttonSize > 0 ? buttonSize : (buttons != null && buttons.Length > 0 ? buttons.Length : 1);
				int count = testList != null ? testList.Count : 0;
				numberOfPages = count <= 0 ? 1 : (count + perPage - 1) / perPage;
				return numberOfPages;
	}

	private void CalculateCurrentPage()
	{
		CalculateTotalPages();
				if (currentPage < 0) currentPage = 0;
				if (currentPage > numberOfPages - 1) currentPage = numberOfPages - 1;
				currentPageList = new System.Collections.Generic.List<string>();
				int perPage = buttonSize > 0 ? buttonSize : (buttons != null && buttons.Length > 0 ? buttons.Length : 1);
				if (testList != null)
				{
					for (int i = currentPage * perPage; i < testList.Count && currentPageList.Count < perPage; i++)
					{
						currentPageList.Add(testList[i]);
					}
				}
	}

	public void IncreaseCurrentPage()
	{
		currentPage++;
				RefreshScroll();
	}

	public void DecreaseCurrentPage()
	{
		currentPage--;
				RefreshScroll();
	}

	public void RefreshScroll()
	{
		CalculateCurrentPage();
				if (buttons != null)
				{
					for (int i = 0; i < buttons.Length; i++)
					{
						var btn = buttons[i];
						if (btn == null) continue;
						bool hasItem = currentPageList != null && i < currentPageList.Count;
						btn.SetActive(hasItem);
						if (hasItem)
						{
							var txt = btn.GetComponentInChildren<UnityEngine.UI.Text>(true);
							if (txt != null) txt.text = currentPageList[i];
						}
					}
				}
				if (scrollUp != null) scrollUp.SetActive(currentPage > 0);
				if (scrollDown != null) scrollDown.SetActive(currentPage < numberOfPages - 1);
				CalculatePageScrollbar();
				CalculateBarPosition();
	}

	private void CalculatePageScrollbar()
	{
		if (scrollbar != null)
				{
					scrollbar.value = CalculatePercentageOfBar(currentPage);
				}
	}

	private void CalculateBarPosition()
	{
		if (scrollbarFake != null && scrollbar != null)
				{
					scrollbarFake.value = scrollbar.value;
				}
	}

	public float CalculatePercentageOfBar(float page)
	{
		if (numberOfPages <= 1)
				{
					return 1f;
				}
				float v = 1f - (page / (numberOfPages - 1));
				return Mathf.Clamp(v, minScrollBarPos, maxScrollBarPos > minScrollBarPos ? maxScrollBarPos : 1f);
	}

	public void ScrollBarMoved()
	{
		if (scrollbar == null || numberOfPages <= 1)
				{
					return;
				}
				float frac = 1f - scrollbar.value;
				currentPage = Mathf.RoundToInt(frac * (numberOfPages - 1));
				RefreshScroll();
	}
}
