public static class RandomUtils
{
	public static T WeightedChoice<T>(params (T choice, float weight)[] choices)
	{
		float totalWeight = 0f;
		foreach (var c in choices) totalWeight += c.weight;
		float roll = UnityEngine.Random.Range(0f, totalWeight);
		float accumulated = 0f;
		for (int i = 0; i < choices.Length; i++)
		{
			if (choices[i].weight <= 0f) continue;
			accumulated += choices[i].weight;
			if (accumulated > roll) return choices[i].choice;
		}
		return choices[choices.Length - 1].choice;
	}
}
