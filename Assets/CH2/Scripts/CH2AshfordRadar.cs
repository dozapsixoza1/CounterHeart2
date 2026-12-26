using UnityEngine;

// Lightweight schematic radar for the ASHFORD street blockout.
public class CH2AshfordRadar : MonoBehaviour
{
    public Transform player;
    public Vector2 mapCenter = Vector2.zero;
    public Vector2 mapSize = new Vector2(34f, 26f);
    public float panelSize = 142f;

    GUIStyle labelStyle;

    void OnGUI()
    {
        if (!player || Time.timeScale == 0f) return;
        float scale = Mathf.Clamp(Screen.width / 900f, .72f, 1.15f);
        float size = panelSize * scale;
        Rect panel = new Rect(16f, 58f, size, size);
        GUI.color = new Color(.025f, .035f, .045f, .82f);
        GUI.DrawTexture(panel, Texture2D.whiteTexture);
        GUI.color = new Color(.65f, .68f, .66f, .85f);
        DrawRect(panel);

        // Schematic street lanes and building blocks.
        GUI.color = new Color(.35f, .37f, .36f, .9f);
        DrawRect(new Rect(panel.x + size * .08f, panel.y + size * .08f, size * .84f, size * .22f));
        DrawRect(new Rect(panel.x + size * .08f, panel.y + size * .70f, size * .84f, size * .22f));
        GUI.color = new Color(.56f, .55f, .49f, .9f);
        GUI.DrawTexture(new Rect(panel.x + size * .08f, panel.y + size * .34f, size * .84f, size * .32f), Texture2D.whiteTexture);

        DrawDot(panel, size, new Vector3(-11f, 0f, 0f), new Color(.9f, .22f, .15f), "A");
        DrawDot(panel, size, new Vector3(11f, 0f, 0f), new Color(.25f, .55f, 1f), "B");

        Vector3 p = player.position;
        float nx = Mathf.Clamp01((p.x - (mapCenter.x - mapSize.x * .5f)) / mapSize.x);
        float nz = Mathf.Clamp01((p.z - (mapCenter.y - mapSize.y * .5f)) / mapSize.y);
        float px = panel.x + nx * size;
        float py = panel.y + (1f - nz) * size;
        GUI.color = Color.white;
        GUI.DrawTexture(new Rect(px - 4f * scale, py - 4f * scale, 8f * scale, 8f * scale), Texture2D.whiteTexture);
        GUI.color = Color.white;
        if (labelStyle == null) labelStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(11 * scale), fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
        GUI.Label(new Rect(panel.x + 5f, panel.y + 3f, size - 10f, 18f * scale), "ASHFORD", labelStyle);
    }

    void DrawDot(Rect panel, float size, Vector3 world, Color color, string label)
    {
        float nx = Mathf.Clamp01((world.x - (mapCenter.x - mapSize.x * .5f)) / mapSize.x);
        float nz = Mathf.Clamp01((world.z - (mapCenter.y - mapSize.y * .5f)) / mapSize.y);
        float x = panel.x + nx * size;
        float y = panel.y + (1f - nz) * size;
        GUI.color = color;
        GUI.DrawTexture(new Rect(x - 5f, y - 5f, 10f, 10f), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(x + 5f, y - 9f, 18f, 18f), label);
    }

    void DrawRect(Rect r)
    {
        GUI.DrawTexture(new Rect(r.x, r.y, r.width, 1f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(r.x, r.yMax - 1f, r.width, 1f), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(r.x, r.y, 1f, r.height), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(r.xMax - 1f, r.y, 1f, r.height), Texture2D.whiteTexture);
    }
}
