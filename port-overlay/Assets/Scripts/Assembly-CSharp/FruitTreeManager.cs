public class FruitTreeManager : TriggerByFactOrTask
{
	private FruitTree[] fruitTrees;

	private void Awake()
	{
		if (fruitTrees == null || fruitTrees.Length == 0)
				{
					fruitTrees = GetComponentsInChildren<FruitTree>(true);
					if (fruitTrees == null || fruitTrees.Length == 0)
					{
						fruitTrees = FindObjectsOfType<FruitTree>();
					}
				}
	}

	public override void Activate()
	{
		base.Activate();
				if (fruitTrees != null)
				{
					foreach (var tree in fruitTrees)
					{
						if (tree != null)
						{
							tree.Activate();
						}
					}
				}
	}

	public override void Deactivate()
	{
		if (fruitTrees != null)
				{
					foreach (var tree in fruitTrees)
					{
						if (tree != null)
						{
							tree.Deactivate();
						}
					}
				}
				base.Deactivate();
	}
}
