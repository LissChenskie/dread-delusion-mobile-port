using UnityEngine;
using UnityEngine.UI;

public class CreditTextHandler : MonoBehaviour
{
	public float scrollAmt;

	public TextAsset creditsEng;

	public Text txtL;

	public Text txtR;

	private Text txtC;

	private Vector3 posZero;

	private Vector3 posOne;

	private Transform tr;

	private string rawString;

	private string[] rawLines;

	private string[] centerLines;

	private string[] leftLines;

	private string[] rightLines;

	public static CreditTextHandler instance;

	private void Awake()
	{
		instance = this;
				tr = transform;
				posZero = tr.position;
				if (txtC == null && txtL != null)
				{
					txtC = txtL;
				}
	}

	private void OnEnable()
	{
		SetText();
	}

	private void Update()
	{
		if (tr != null && scrollAmt != 0f)
				{
					tr.position += Vector3.up * scrollAmt * Time.unscaledDeltaTime;
					if (tr.position.y > posZero.y + 500f)
					{
						tr.position = posZero;
					}
				}
	}

	private void SetText()
	{
		if (creditsEng == null)
				{
					UnityEngine.Debug.LogWarning("[CreditTextHandler] no credits text asset");
					return;
				}
				rawString = creditsEng.text;
				rawLines = rawString.Split('\n');
				if (rawLines == null || rawLines.Length == 0)
				{
					return;
				}
				var left = new System.Collections.Generic.List<string>();
				var center = new System.Collections.Generic.List<string>();
				var right = new System.Collections.Generic.List<string>();
				for (int i = 0; i < rawLines.Length; i++)
				{
					string line = rawLines[i] ?? "";
					if (i % 3 == 0) left.Add(line);
					else if (i % 3 == 1) center.Add(line);
					else right.Add(line);
				}
				leftLines = left.ToArray();
				centerLines = center.ToArray();
				rightLines = right.ToArray();
				if (txtL != null) txtL.text = string.Join("\n", leftLines);
				if (txtC != null) txtC.text = string.Join("\n", centerLines);
				if (txtR != null) txtR.text = string.Join("\n", rightLines);
	}
}
