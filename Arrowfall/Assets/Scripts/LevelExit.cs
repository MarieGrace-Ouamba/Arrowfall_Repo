using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    public string nextLevel = "Level2_Castle";
    public GateController gate;

    private bool loading = false;

    void OnTriggerEnter(Collider other)
    {
        PlayerHealth health = other.GetComponent<PlayerHealth>();

        if (health != null && gate.IsOpen() && !loading)
        {
            loading = true;
            StartCoroutine(LoadNextLevel(health.GetHealth()));
        }
    }

    IEnumerator LoadNextLevel(int savedHealth)
    {
        DontDestroyOnLoad(gameObject);
        yield return SceneManager.LoadSceneAsync(nextLevel);
        yield return null;

        PlayerHealth newPlayer = FindFirstObjectByType<PlayerHealth>();
        newPlayer.TakeDamage(newPlayer.maxHealth - savedHealth);

        Destroy(gameObject);
    }
}
