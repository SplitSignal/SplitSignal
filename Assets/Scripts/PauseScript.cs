using UnityEngine;
using UnityEngine.SceneManagement;
public class PauseMenu : MonoBehaviour
{
    public static bool IsOpen { get; private set; }

    void OnDisable()
    {
        IsOpen = false;
    }
    void LateUpdate()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            IsOpen = !IsOpen;
            if (!IsOpen) SetCursorLocked(true);
        }

        if (IsOpen) SetCursorLocked(false);
    }

    void OnGUI()
    {
        if (!IsOpen) return;

        // Dimer
        GUI.color = new Color(0f, 0f, 0f, 0.65f);
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        float scale = Screen.height / 1080f;
        var title = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.RoundToInt(36 * scale),
            alignment = TextAnchor.MiddleCenter
        };
        var code = new GUIStyle(title)
        {
            fontSize = Mathf.RoundToInt(96 * scale),
            fontStyle = FontStyle.Bold
        };
        var hint = new GUIStyle(title)
        {
            fontSize = Mathf.RoundToInt(24 * scale)
        };

        float mid = Screen.height / 2f;
        GUI.Label(new Rect(0, mid - 140 * scale, Screen.width, 50 * scale), "Session Code", title);
        GUI.Label(new Rect(0, mid - 70 * scale, Screen.width, 120 * scale), APIClient.SessionCode ?? "...", code);
        GUI.Label(new Rect(0, mid + 80 * scale, Screen.width, 40 * scale), "Press Tab to close", hint);

        var button = new GUIStyle(GUI.skin.button)
        {
            fontSize = Mathf.RoundToInt(28 * scale)
        };
        float w = 260 * scale, h = 60 * scale;
        if (GUI.Button(new Rect((Screen.width - w) / 2f, mid + 150 * scale, w, h), "Reset Game", button))
        {
            ResetGame();
        }
    }

    private static void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    private void ResetGame()
    {
        IsOpen = false;

        if (APIClient.Instance != null) Destroy(APIClient.Instance.gameObject);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}