using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "CardArtDatabase", menuName = "KAI/Card Art Database")]
public class CardArtDatabase : ScriptableObject
{
    [System.Serializable]
    public class Entry
    {
        public string cardName;
        public Sprite artwork;
    }

    public List<Entry> entries = new List<Entry>();

    public Sprite GetArt(string cardName)
    {
        var entry = entries.Find(e => e.cardName == cardName);
        return entry?.artwork;
    }
}