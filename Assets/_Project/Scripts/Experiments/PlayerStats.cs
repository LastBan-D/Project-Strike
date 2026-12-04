using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [SerializeField] private string playerName = "Recruit";
    [SerializeField] private int health = 100;
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private int armor = 50;
    [SerializeField] private int ammo = 30;

    private void Start()
    {
        Debug.Log($"Player: {playerName}");
        Debug.Log($"HP: {health}/{maxHealth}, armor: {armor}, ammo: {ammo}");

        // Cast one operand to float, otherwise integer division drops the fraction.
        float healthPercent = (float)health / maxHealth * 100f;
        Debug.Log($"Health: {healthPercent:F1}%");
    }
}
