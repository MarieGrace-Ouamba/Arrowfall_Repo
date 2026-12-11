
// During the boss fight, when the player's health drops to half or less a hint appears once on the screen (it uses the ObjectiveManager).

using UnityEngine;

public class LowHealthHint : MonoBehaviour
{
    public BossHealth boss;          
    public BossChase bossChase;      
    public string hint = "You are hurt! Maybe those barrels hide something that can heal you...";

    private PlayerHealth player;
    private bool shown = false;

    void Start()
    {
        player = FindFirstObjectByType<PlayerHealth>();
    }

    void Update()
    {
        if (shown || player == null)
        {
            return;
        }

       
        if (!bossChase.enabled || boss.IsDead())
        {
            return;
        }

        // Half health or less
        if (player.GetHealth() <= player.maxHealth * 0.5f)
        {
            shown = true;
            ObjectiveManager.Instance.ShowMessage(hint);
        }
    }
}