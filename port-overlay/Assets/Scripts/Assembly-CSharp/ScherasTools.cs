using UnityEngine;

public static class ScherasTools
{
	public static string GetPathAsString(this Transform current)
	{
		if (current.parent == null) return "/" + current.name;
		return GetPathAsString(current.parent) + "/" + current.name;
	}
}
