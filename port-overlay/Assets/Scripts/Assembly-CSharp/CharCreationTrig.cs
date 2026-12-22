using UnityEngine;

public class CharCreationTrig : MonoBehaviour
{
	private void OnTriggerEnter(Collider other)
	{
		if (other == null)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if (isPlayer || other.CompareTag("Player"))
				{
					var books = DelusionBooks.Instance;
					if (books != null)
					{
						books.StartCharCreation();
					}
				}
	}

	private void OnTriggerExit(Collider other)
	{
		if (other == null)
				{
					return;
				}
				bool isPlayer = PlayerMove.instance != null && (other.gameObject == PlayerMove.instance.gameObject || other.GetComponentInParent<PlayerMove>() != null);
				if (isPlayer || other.CompareTag("Player"))
				{
					var books = DelusionBooks.Instance;
					if (books != null)
					{
						books.StartCharCreation(); // ISIL: выход из зоны тоже вызывает StartCharCreation; юность открывает закрытие записки (BookButtonExit)
					}
				}
	}
}
