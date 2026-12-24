using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Match3Game : MonoBehaviour
{
    public static string resultMessage = "win";
    public Image[] tiles = new Image[36];
    public Color[] colors = { Color.white, Color.black, new Color(0.35f, 0.35f, 0.35f) };
    public TextMeshProUGUI scoreText;
    private int firstIndex = -1;
    private int score = 0;

    void Start()
    {
        for (int i = 0; i < tiles.Length; i++)
        {
            int index = i;
            Color c = colors[Random.Range(0, colors.Length)];
            while ((i % 9 >= 2 && tiles[i - 1].color == c && tiles[i - 2].color == c) ||
                   (i >= 18 && tiles[i - 9].color == c && tiles[i - 18].color == c))
            {
                c = colors[Random.Range(0, colors.Length)];
            }
            tiles[i].color = c;

            var trigger = tiles[i].gameObject.AddComponent<EventTrigger>();
            var entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
            entry.callback.AddListener((_) => OnTileClick(index));
            trigger.triggers.Add(entry);
        }
    }

    void OnTileClick(int clicked)
    {
        if (firstIndex == -1)
        {
            firstIndex = clicked;
            tiles[firstIndex].transform.localScale = Vector3.one * 1.15f;
            return;
        }

        tiles[firstIndex].transform.localScale = Vector3.one;
        if (firstIndex != clicked)
        {
            SwapColors(firstIndex, clicked);
            CheckAllMatches();
        }
        firstIndex = -1;
    }

    void SwapColors(int a, int b)
    {
        Color temp = tiles[a].color;
        tiles[a].color = tiles[b].color;
        tiles[b].color = temp;
    }

    bool CheckAllMatches()
    {
        bool found = false;
        for (int r = 0; r < 4; r++)
        {
            for (int c = 0; c < 9; c++)
            {
                int i = r * 9 + c;
                Color col = tiles[i].color;
                if (c < 7 && tiles[i + 1].color == col && tiles[i + 2].color == col)
                {
                    ClearThree(i, i + 1, i + 2); found = true;
                }
                if (r < 2 && tiles[i + 9].color == col && tiles[i + 18].color == col)
                {
                    ClearThree(i, i + 9, i + 18); found = true;
                }
            }
        }
        return found;
    }

    void ClearThree(int a, int b, int c)
    {
        score += 30;
        if (scoreText != null) scoreText.text = "Очки: " + score;
        if (score >= 300)
        {
            resultMessage = "you win!";
            SceneManager.LoadScene("restart");
        }
        tiles[a].color = colors[Random.Range(0, colors.Length)];
        tiles[b].color = colors[Random.Range(0, colors.Length)];
        tiles[c].color = colors[Random.Range(0, colors.Length)];
    }
}