using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] int maxHealth = 10;

    public int Max { get { return maxHealth; } }
    public int Current { get; private set; }

    void Awake()
    {
        Current = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        Current = Mathf.Max(0, Current - amount);
    }

    public void Heal(int amount)
    {
        Current = Mathf.Min(maxHealth, Current + amount);
    }
}
