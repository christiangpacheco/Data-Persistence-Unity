#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuUIHandler : MonoBehaviour
{
    public void Start()
    {
        TextMeshProUGUI bestScoreText = GameObject.Find("BestScore (TMP)").GetComponent<TextMeshProUGUI>();
        bestScoreText.text = $"Best Score: {MainManager.Instance.bestScoreNickname} : {MainManager.Instance.bestScore}";
    }

    public void StartGame()
    {
        SceneManager.LoadScene("game");
    }

    public void Exit()
    {
    #if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
    #else
            Application.Quit(); // original code to quit Unity player
    #endif
    }

    public void SaveNickname( string value)
    {
        Debug.Log("Valor recebido: [" + value + "]");
        Debug.Log("Tamanho: " + value.Length); 

        MainManager.Instance.nickname = value;
        Debug.Log("MainManager.Instance.nickname "+ MainManager.Instance.nickname);
    }
}
