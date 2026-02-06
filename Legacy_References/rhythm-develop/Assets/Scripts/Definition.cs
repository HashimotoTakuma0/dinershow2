public static class Definition
{
	public const int Angle = 45;
	public const int MAX_LEVEL = 3;
	public static readonly int[] RANK_UP_SCORE_RATE = {30, 70, 100};

	public enum Difficulty
	{
		Normal,
		Hard,
	}

	public enum CameraMode
	{
		Off,
		Out,
		In,
	}
}
