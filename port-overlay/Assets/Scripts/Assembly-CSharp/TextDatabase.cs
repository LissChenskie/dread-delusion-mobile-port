using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "TextAssetDatabase", menuName = "ScriptableObjects/TextAssetDatabase", order = 1)]
public class TextDatabase : ScriptableObject
{
	public List<TagToTextSet> TaggedAssets;

	public List<TextStyleSet> TaggedStyles;

	public TextAsset GetTaggedTxtAsset(string iTag)
	{
		foreach (var entry in TaggedAssets)
		{
			if (entry.Tag.Equals(iTag)) return entry.TxtAsset;
		}
		return null;
	}

	public string GetTaggedStyle(string iStyleTag)
	{
		foreach (var entry in TaggedStyles)
		{
			if (entry.Tag.Equals(iStyleTag)) return entry.StyleStr;
		}
		return null;
	}
}
