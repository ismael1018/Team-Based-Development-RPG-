using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class GameScreens : MonoBehaviour
{

    public static GameScreens Instance; 


    [SerializeField] private TMP_Text gameTimer;
    [SerializeField] private TMP_Text gameIntroText;
    [SerializeField] private List<GameObject> playerLives;
    [SerializeField] private GameObject playerLivesHolder;
    [SerializeField] private GameObject heart;


    void Awake()
    {
        /*
        GameObject canvasObject = new GameObject("GameFlowCanvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        canvasObject.AddComponent<UnityEngine.UI.CanvasScaler>();
        canvasObject.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        screenRoot = canvasObject;
        GameObject textObject = new GameObject("GameFlowText");
        textObject.transform.SetParent(canvasObject.transform, false);
        messageText = textObject.AddComponent<TextMeshProUGUI>();
        messageText.alignment = TextAlignmentOptions.Center;
        messageText.fontSize = 40;
        messageText.color = Color.white;
        RectTransform rect = messageText.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(30, 30);
        rect.offsetMax = new Vector2(-30, -30);
        */
        GameScreens.Instance = this;


        DontDestroyOnLoad(this);
        HideAll();
    }
        
    public void ShowText(string message)
    {
        gameIntroText.gameObject.SetActive(true);
        gameIntroText.text = message;
    }

    public void ShowTimer()
    {
        gameTimer.gameObject.SetActive(true);
    }

    public void HideTimer()
    {
        gameTimer.gameObject.SetActive(false);
    }

    public void SetTimerNum(string time)
    {
        gameTimer.text = "Timer: " + time;
    }

    public void HideText()
    {
        gameIntroText.gameObject.SetActive(true);
        gameIntroText.text = " ";
    }

    public void ChangePlayerLife(int playerHealth)
    {

        if (playerHealth == 0)
        {
            return;
        }

        for(int i = 0; i < playerHealth; i++)
        {
            playerLives[i].SetActive(true);
        }

    }

    public void ResetPlayerLife(int startingLives)
    {
        float factor = -180f;

        for(int i = 0; i < startingLives;i++)
        {
            GameObject newHeart = Instantiate(heart);
            newHeart.transform.SetParent(playerLivesHolder.transform);
            playerLives.Add(newHeart);
            Transform lifePos = playerLivesHolder.transform;
            newHeart.GetComponent<RectTransform>().position = lifePos.position;

            Vector3 newPos = new Vector3(factor, 0, 0);
            newHeart.GetComponent<RectTransform>().localPosition = newPos;

            factor += 75;
        }
    }


    public void HideAll()
    {
        if (gameTimer != null || gameIntroText != null)
        {
            gameTimer.gameObject.SetActive(false);
            gameIntroText.gameObject.SetActive(false);
            playerLivesHolder.gameObject.SetActive(false);
            
        }
    }

}