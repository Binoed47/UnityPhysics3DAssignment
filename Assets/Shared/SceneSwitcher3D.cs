using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SceneSwitcher3D : MonoBehaviour
{
    static readonly string[] Scenes =
    {
        "Task1_Explosion3D",
        "Task2_DragAndDrop3D",
        "Task3_WreckingBall3D",
        "Task4_Car3D"
    };

    static readonly string[] Labels =
    {
        "1: Explosion",
        "2: Drag & Drop",
        "3: Wrecking Ball",
        "4: Motor Car"
    };

    static SceneSwitcher3D instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        if (instance != null) return;

        var go = new GameObject("SceneSwitcher3D");
        instance = go.AddComponent<SceneSwitcher3D>();
        DontDestroyOnLoad(go);
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame) LoadScene(0);
        else if (Keyboard.current.digit2Key.wasPressedThisFrame) LoadScene(1);
        else if (Keyboard.current.digit3Key.wasPressedThisFrame) LoadScene(2);
        else if (Keyboard.current.digit4Key.wasPressedThisFrame) LoadScene(3);
    }

    void OnGUI()
    {
        string current = SceneManager.GetActiveScene().name;

        GUILayout.BeginArea(new Rect(12f, 12f, 540f, 40f));
        GUILayout.BeginHorizontal();

        for (int i = 0; i < Scenes.Length; i++)
        {
            Color prev = GUI.backgroundColor;
            GUI.backgroundColor = current == Scenes[i] ? new Color(0.3f, 0.8f, 0.4f) : Color.white;

            if (GUILayout.Button(Labels[i], GUILayout.Height(30f)))
                LoadScene(i);

            GUI.backgroundColor = prev;
        }

        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }

    public static void LoadScene(int index)
    {
        if (index >= 0 && index < Scenes.Length)
            SceneManager.LoadScene(Scenes[index]);
    }
}
