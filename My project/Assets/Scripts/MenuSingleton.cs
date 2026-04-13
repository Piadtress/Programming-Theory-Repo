using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSingleton : MonoBehaviour
{
    public static MenuSingleton Instance;
    public string nickName;
    [SerializeField] TMP_InputField txtBox;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void StartGame()
    {
        nickName = txtBox.text;
        SceneManager.LoadScene(1);
    }
}
