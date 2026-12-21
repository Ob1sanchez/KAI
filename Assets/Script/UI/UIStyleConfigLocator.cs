using UnityEngine;

public class UIStyleConfigLocator : MonoBehaviour
{
    public static UIStyleConfigLocator Instance { get; private set; }
    public UIStyleConfig Config;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }
}