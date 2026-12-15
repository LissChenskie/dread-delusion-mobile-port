using UnityEngine;

public class ThrowablePool : MonoBehaviour
{
	public Transform defaultPosition;

	public WeaponColliderBase.WeaponOwner weaponOwner;

	public GameObject[] ThrownItems;

	// Порт (batch63): бросок из пула сцены от defaultPosition по взгляду камеры.
	public void Throw(int which)
	{
		if (ThrownItems == null || ThrownItems.Length == 0)
		{
			UnityEngine.Debug.LogWarning("[ThrowablePool] Throw: empty pool");
			return;
		}
		int idx = ((which % ThrownItems.Length) + ThrownItems.Length) % ThrownItems.Length;
		var go = ThrownItems[idx];
		if (go == null)
		{
			return;
		}
		var item = go.GetComponent<ThrowableItem>();
		Vector3 origin;
		Quaternion rot;
		if (defaultPosition != null)
		{
			origin = defaultPosition.position;
			rot = defaultPosition.rotation;
		}
		else
		{
			var cam = PortBootstrap.PlayerCam;
			if (cam == null)
			{
				return;
			}
			origin = cam.transform.position + cam.transform.forward * 1.2f;
			rot = cam.transform.rotation;
		}
		go.transform.position = origin;
		go.transform.rotation = rot;
		if (item != null)
		{
			item.weaponOwner = weaponOwner;
		}
		go.SetActive(true);
		var rb = go.GetComponent<Rigidbody>();
		if (rb != null)
		{
			if (item != null)
			{
				rb.isKinematic = false;
				rb.velocity = rot * Vector3.forward * item.ThrowForce();
			}
		}
		UnityEngine.Debug.Log($"[ThrowablePool] threw #{idx} '{go.name}' owner={weaponOwner}");
	}
}
