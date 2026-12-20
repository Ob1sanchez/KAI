using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(GridLayoutGroup))]
public class DeckListGridConfigurator : MonoBehaviour
{
    [Header("Configuración del Grid")]
    [Tooltip("Ancho de cada carta en el mazo")]
    public float cellWidth = 120f;
    [Tooltip("Alto de cada carta en el mazo")]
    public float cellHeight = 160f;
    [Tooltip("Espaciado horizontal entre cartas")]
    public float spacingX = 8f;
    [Tooltip("Espaciado vertical entre cartas")]
    public float spacingY = 8f;
    [Tooltip("Número de columnas (0 = automático según el ancho)")]
    public int columns = 3;
    [Tooltip("Padding superior para dejar espacio al contador 40/40")]
    public float paddingTop = 60f;
    [Tooltip("Padding lateral")]
    public float paddingSides = 10f;
    [Tooltip("Padding inferior")]
    public float paddingBottom = 10f;

    private GridLayoutGroup grid;
    private RectTransform rect;

    private void Awake()
    {
        Apply();
    }

    private void OnValidate()
    {
        Apply();
    }

    public void Apply()
    {
        grid = GetComponent<GridLayoutGroup>();
        rect = GetComponent<RectTransform>();

        if (grid == null || rect == null) return;

        grid.cellSize = new Vector2(cellWidth, cellHeight);
        grid.spacing = new Vector2(spacingX, spacingY);
        grid.padding = new RectOffset(
            Mathf.RoundToInt(paddingSides),
            Mathf.RoundToInt(paddingSides),
            Mathf.RoundToInt(paddingTop),
            Mathf.RoundToInt(paddingBottom)
        );
        grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
        grid.startAxis = GridLayoutGroup.Axis.Horizontal;
        grid.childAlignment = TextAnchor.UpperCenter;

        if (columns > 0)
        {
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = columns;
        }
        else
        {
            // Automático: calcula columnas según el ancho del RectTransform
            float availableWidth = rect.rect.width - paddingSides * 2f;
            int autoCols = Mathf.Max(1, Mathf.FloorToInt((availableWidth + spacingX) / (cellWidth + spacingX)));
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = autoCols;
        }

        // Asegurar ContentSizeFitter para scroll vertical
        var fitter = GetComponent<ContentSizeFitter>();
        if (fitter == null) fitter = gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
    }
}