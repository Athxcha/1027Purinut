using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    public int coins;
    public int lastChapterIndex;

    public List<int> unlockedChapters = new List<int>();
}