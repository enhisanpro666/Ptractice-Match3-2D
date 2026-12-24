using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class game : MonoBehaviour
{
    public TextMeshProUGUI resultTitle; 

    void Start()
    {
        if (resultTitle != null)
        {
            resultTitle.text = Match3Game.resultMessage;
        }
    }

    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}