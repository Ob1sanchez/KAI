using UnityEngine;
using System.Collections.Generic;
using System;

public class ActionLog : MonoBehaviour
{
    public static ActionLog Instance { get; private set; }

    [Header("Configuración")]
    public int maxEntries = 6;

    private List<string> entries = new List<string>();
    public event Action OnLogUpdated;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;
    }

    public void AddEntry(string message)
    {
        entries.Add(message);
        if (entries.Count > maxEntries)
        {
            entries.RemoveAt(0);
        }
        OnLogUpdated?.Invoke();
    }

    public List<string> GetEntries() => entries;
}