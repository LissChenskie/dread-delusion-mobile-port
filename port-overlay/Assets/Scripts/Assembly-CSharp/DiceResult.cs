public class DiceResult
{
	public DiceNumber requiredNumber;

	public DiceNumber resultNumber;

	public bool isSuccess;

	public bool isNearMiss;

	public DiceResult(DiceNumber requiredNum, DiceNumber resultNum, bool isSuccess, bool isNearMiss)
	{
		requiredNumber = requiredNum;
				resultNumber = resultNum;
				this.isSuccess = isSuccess;
				this.isNearMiss = isNearMiss;
	}
}
