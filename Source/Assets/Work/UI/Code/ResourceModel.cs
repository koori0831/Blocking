using R3;
using System;
using UnityEngine;

public class ResourceModel : IDisposable
{
    public ReactiveProperty<int> Gold { get; private set; }
    public ReactiveProperty<int> Health { get; private set; }

    private int _maxGold = 100000000;
    private int _maxHealth = 10;

    public ResourceModel(int initialHealth, int initialGold)
    {
        Gold = new ReactiveProperty<int>(Mathf.Clamp(initialGold, 0, _maxGold));
        Health = new ReactiveProperty<int>(Mathf.Clamp(initialHealth, 0, _maxHealth));
    }
    public void AddGold(int amount)
    {
        Gold.Value = Mathf.Clamp(Gold.Value + amount, 0, _maxGold);
    }
    public void AddHealth(int amount)
    {
        Health.Value = Mathf.Clamp(Health.Value + amount, 0, _maxHealth);
    }
    public void SubtractGold(int amount)
    {
        Gold.Value = Mathf.Clamp(Gold.Value - amount, 0, _maxGold);
    }
    public void SubtractHealth(int amount)
    {
        Health.Value = Mathf.Clamp(Health.Value - amount, 0, _maxHealth);
    }
    public void Dispose()
    {
        Gold?.Dispose();
        Health?.Dispose();
    }
}
