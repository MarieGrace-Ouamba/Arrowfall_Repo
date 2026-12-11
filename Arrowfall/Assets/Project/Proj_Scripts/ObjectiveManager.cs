using TMPro;
using UnityEngine;

public class ObjectiveManager : MonoBehaviour
{
    public static ObjectiveManager Instance;   

    public TMP_Text messageText;              
    public float showTime = 5f;                
    void Awake()
    {
        Instance = this;
        GameProgress.Reset();                  // start the level with nothing collected
    }

    void Start()
    {
        messageText.gameObject.SetActive(false);
    }

    public void ShowMessage(string text)
    {
        messageText.text = text;
        messageText.gameObject.SetActive(true);

        CancelInvoke("HideMessage");
        float time = Mathf.Max(showTime, text.Length * 0.1f);   // longer text stays longer
        Invoke("HideMessage", time);
    }

    void HideMessage()
    {
        messageText.gameObject.SetActive(false);
    }
}