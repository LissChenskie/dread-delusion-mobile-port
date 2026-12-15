using UnityEngine;
using UnityEngine.UI;

public class LibraryBook : MonoBehaviour
{
	public string bookID;

	public BookState bookState;

	public GameObject[] bookToEnable;

	[Header("Optional UI")]
	public Button bookUIBtn;

	public Text bookTitle;

	private void Start()
	{
		RefreshBookData();
				if (bookUIBtn != null)
				{
					bookUIBtn.onClick.AddListener(OnBookBtnClick);
				}
	}

	private void OnDestroy()
	{
		if (bookUIBtn != null)
				{
					bookUIBtn.onClick.RemoveListener(OnBookBtnClick);
				}
	}

	private void OnEnable()
	{
		RefreshBookData();
	}

	private void OnBookBtnClick()
	{
		var books = DelusionBooks.Instance;
				if (books != null && books.StartBook(bookID, bookState, true))
				{
					var ds = DelusionStats.Instance;
					if (ds != null && !string.IsNullOrEmpty(bookID))
					{
						ds.AddToBookList(bookID);
					}
				}
	}

	public bool CheckThisBook()
	{
		var ds = DelusionStats.Instance;
				return ds != null && !string.IsNullOrEmpty(bookID) && ds.CheckBookList(bookID);
	}

	public void RefreshBookData()
	{
		if (bookTitle != null)
				{
					bookTitle.text = GetTitleString();
				}
				if (bookToEnable != null)
				{
					bool read = CheckThisBook();
					foreach (var go in bookToEnable)
					{
						if (go != null) go.SetActive(read);
					}
				}
	}

	private string GetTitleString()
	{
		var tf = DelusionTextFiles.Instance;
				var book = tf != null ? tf.ReturnBook(bookID) : null;
				if (book != null && !string.IsNullOrEmpty(book.bookTitle))
				{
					return book.bookTitle;
				}
				return bookID ?? "";
	}
}
