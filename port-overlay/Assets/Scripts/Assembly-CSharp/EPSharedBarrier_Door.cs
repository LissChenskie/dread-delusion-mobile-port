public class EPSharedBarrier_Door : EPSharedBarrier
{
	public EP_DoorParams doorParameters;

	protected override void Init()
	{
		base.Init();
				if (doorParameters != null)
				{
					doorParameters.Init();
				}
	}

	protected override void SetTransAmt(float f)
	{
		base.SetTransAmt(f);
				if (doorParameters != null)
				{
					doorParameters.UpdateTr(f);
				}
	}
}
