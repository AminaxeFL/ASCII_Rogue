using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] int maxHealth = 10;
    int bonusHealth;

    public int Max { get { return maxHealth + bonusHealth; } }
    public int BaseMax { get { return maxHealth; } }
    public int Bonus { get { return bonusHealth; } }
    public int Current { get; private set; }

    void Awake()
    {
        Current = maxHealth;
    }

    public void SetBonus(int amount)
    {
        int oldMax = Max;
        bonusHealth = Mathf.Max(0, amount);
        int newMax = Max;
        if (newMax > oldMax) Current = Mathf.Min(newMax, Current + (newMax - oldMax));
        else if (Current > newMax) Current = newMax;
    }

    public void TakeDamage(int amount)
    {
        Current = Mathf.Max(0, Current - amount);
    }

    public void Heal(int amount)
    {
        Current = Mathf.Min(Max, Current + amount);
    }

    public void Restore(int bonus, int current)
    {
        bonusHealth = Mathf.Max(0, bonus);
        Current = Mathf.Clamp(current, 0, Max);
    }
}
