using UnityEngine;
using TMPro;

public class KeyPickup : MonoBehaviour
{
    [Range(1, 3)]
    public int keyNumber = 1;

    public static bool hasKey1;
    public static bool hasKey2;
    public static bool hasKey3;

    public TMP_Text objectiveText;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetKeys()
    {
        hasKey1 = false;
        hasKey2 = false;
        hasKey3 = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        switch (keyNumber)
        {
            case 1:
                hasKey1 = true;

                if (objectiveText != null)
                {
                    objectiveText.text =
                        "<color=#E9C77A>Key 1 collected!</color>\n" +
                        "Go to the furthest building from the entrance!\n\n" +
                        "<size=28>Press [E] to continue</size>";

                    objectiveText.gameObject.SetActive(true);
                }

                break;

            case 2:
                hasKey2 = true;

                if (objectiveText != null)
                {
                    objectiveText.text =
                        "<color=#E9C77A>Key 2 collected!</color>\n" +
                        "Return to the castle entrance and open the door on your right.\n\n" +
                        "<size=28>Press [E] to continue</size>";

                    objectiveText.gameObject.SetActive(true);
                }

                break;

            case 3:
                hasKey3 = true;
                break;

            default:
                return;
        }

        Debug.Log("Key " + keyNumber + " collected!");
        gameObject.SetActive(false);
    }
}