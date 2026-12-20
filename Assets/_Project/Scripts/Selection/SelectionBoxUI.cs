
using UnityEngine;

public class SelectionBoxUI : MonoBehaviour
{
    [SerializeField] private Color boxColor = new Color(0f, 1f, 1f, 0.2f);
    [SerializeField] private Color borderColor = Color.cyan;

    private Vector2 startPosition;
    private Vector2 currentPosition;
    private bool isVisible;

    public void StartBox(Vector2 position)
    {
        startPosition = position;
        currentPosition = position;
        isVisible = true;
    }

    public void UpdateBox(Vector2 position)
    {
        currentPosition = position;
    }

    public void HideBox()
    {
        isVisible = false;
    }

    private void OnGUI()
    {
        if (!isVisible)
            return;

        Vector2 min = Vector2.Min(startPosition, currentPosition);
        Vector2 max = Vector2.Max(startPosition, currentPosition);

        // Ekran koordinatlarını GUI koordinatlarına dönüştür.
        min.y = Screen.height - max.y;
        max.y = Screen.height - Vector2.Min(startPosition, currentPosition).y;

        Rect rect = Rect.MinMaxRect(min.x, min.y, max.x, max.y);

        Color previousColor = GUI.color;

        GUI.color = boxColor;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);

        GUI.color = borderColor;

        GUI.DrawTexture(new Rect(rect.xMin, rect.yMin, rect.width, 2f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(rect.xMin, rect.yMax - 2f, rect.width, 2f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(rect.xMin, rect.yMin, 2f, rect.height), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(rect.xMax - 2f, rect.yMin, 2f, rect.height), Texture2D.whiteTexture);

        GUI.color = previousColor;
    }
}
