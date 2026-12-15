using System.Collections.Generic;
using UnityEngine;

public class RebindMenuPanel : MonoBehaviour
{
	[SerializeField]
	private List<RebindActionEntry> rebindActionEntries;

	public void SetLayout(bool console)
	{
		if (rebindActionEntries == null)
				{
					rebindActionEntries = new System.Collections.Generic.List<RebindActionEntry>(GetComponentsInChildren<RebindActionEntry>(true));
				}
				foreach (var entry in rebindActionEntries)
				{
					if (entry != null)
					{
						entry.SetLayout(console);
					}
				}
	}
}
