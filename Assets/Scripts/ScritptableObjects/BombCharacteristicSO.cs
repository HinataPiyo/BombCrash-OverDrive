using UnityEngine;

public enum BombCharacteristic { None = -1, Chain, }
public enum State { Locked, Unlocked, Equipped }
public abstract class BombCharacteristicSO : ScriptableObject
{
    public BombCharacteristic type;
    public string characteristicName;
    public string description;
    public int releaseCost;
    public Sprite icon;

    public abstract int GetMaxLevel();
}