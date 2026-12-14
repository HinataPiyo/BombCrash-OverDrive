using UnityEngine;

public enum BombCharacteristic { None = -1, Chain, TimeRewind, AttachmentBomb }
public enum State { Locked, Unlocked, Equipped }
public abstract class BombCharacteristicSO : ScriptableObject
{
    public BombCharacteristic type;
    public string characteristicName;
    public int releaseCost;
    public Sprite icon;

    public abstract int GetMaxLevel();
    public abstract bool IsMaxLevel(int level);
    public abstract string GetDescription();
}