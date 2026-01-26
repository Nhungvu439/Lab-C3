using UnityEngine;
using System;

public class PlayerHealth : MonoBehaviour
{
    public int health = 100;

    public int CurrentHealth => health;

    public event Action<int> OnHealthChanged;
    public event Action OnDeath;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
        {
            health -= 10;
            OnHealthChanged?.Invoke(health);

            if (health <= 0)
            {
                OnDeath?.Invoke();
            }
        }
    }
}
