using System;
using System.Collections.Generic;

public static class ComponentCache
{
	public static Dictionary<string, Type> Registrations;

	static ComponentCache()
	{
		Registrations = new Dictionary<string, Type>();
	}
}
