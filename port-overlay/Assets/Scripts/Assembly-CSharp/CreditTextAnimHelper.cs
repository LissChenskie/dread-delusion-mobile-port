using UnityEngine;

public class CreditTextAnimHelper : MonoBehaviour
{
	public float scrollAmt;

	private CreditTextHandler c;

	private void Awake()
	{
		if (c == null)
				{
					c = GetComponent<CreditTextHandler>();
				}
				if (c == null)
				{
					c = FindObjectOfType<CreditTextHandler>();
				}
	}

	private void OnEnable()
	{
		if (c != null)
				{
					c.scrollAmt = scrollAmt;
				}
	}

	private void OnDisable()
	{
	c.gameObject.SetActive(false);
	}

	private void Update()
	{
		if (c != null)
				{
					c.scrollAmt = scrollAmt;
				}
	}
}
