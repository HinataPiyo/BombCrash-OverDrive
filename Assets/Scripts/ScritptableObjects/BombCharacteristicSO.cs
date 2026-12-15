using UnityEngine;
using System;
using System.Collections.Generic;

public enum BombCharacteristic { None = -1, Chain = 0, TimeRewind = 1, AttachmentBomb = 2 }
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

public class BombCharacteristicProgress
{
    readonly Dictionary<BombCharacteristic, BombCharacteristicSO> catalog = new Dictionary<BombCharacteristic, BombCharacteristicSO>();
    Dictionary<BombCharacteristic, State> states = new Dictionary<BombCharacteristic, State>();
    BombCharacteristic equipped = BombCharacteristic.None;

    public BombCharacteristicSO Equipped => equipped == BombCharacteristic.None ? null : catalog[equipped];

    public BombCharacteristicProgress(IReadOnlyList<BombCharacteristicSO> characteristics)
    {
        if (characteristics == null || characteristics.Count == 0)
            throw new ArgumentException("Bomb characteristic catalog is empty.");

        foreach (var characteristic in characteristics)
        {
            if (characteristic == null || characteristic.type == BombCharacteristic.None ||
                !Enum.IsDefined(typeof(BombCharacteristic), characteristic.type) || catalog.ContainsKey(characteristic.type))
                throw new ArgumentException("Bomb characteristic catalog contains a missing or duplicate type.");

            catalog.Add(characteristic.type, characteristic);
            states.Add(characteristic.type, State.Locked);
        }
    }

    public State GetState(BombCharacteristic type) => states[type];

    public void Unlock(BombCharacteristic type)
    {
        if (states[type] != State.Locked) throw new InvalidOperationException("Characteristic is not locked.");
        states[type] = State.Unlocked;
    }

    public void Equip(BombCharacteristic type)
    {
        if (states[type] != State.Unlocked) throw new InvalidOperationException("Characteristic is not unlocked.");
        if (equipped != BombCharacteristic.None) states[equipped] = State.Unlocked;
        states[type] = State.Equipped;
        equipped = type;
    }

    public PlayerSaveData.CharacteristicProgress Capture()
    {
        var result = new PlayerSaveData.CharacteristicProgress();
        foreach (var entry in states)
            result.states.Add(new PlayerSaveData.CharacteristicState { type = entry.Key, state = entry.Value });
        return result;
    }

    public bool TryRestore(PlayerSaveData.CharacteristicProgress progress, out string error)
    {
        if (progress.states == null)
        {
            error = "爆弾特性の状態一覧がありません。";
            return false;
        }

        var restored = new Dictionary<BombCharacteristic, State>();
        BombCharacteristic restoredEquipped = BombCharacteristic.None;
        foreach (var entry in progress.states)
        {
            if (entry == null || !catalog.ContainsKey(entry.type) || restored.ContainsKey(entry.type) ||
                (entry.state != State.Locked && entry.state != State.Unlocked && entry.state != State.Equipped))
            {
                error = "爆弾特性の種類または状態が不正です。";
                return false;
            }

            if (entry.state == State.Equipped)
            {
                if (restoredEquipped != BombCharacteristic.None)
                {
                    error = "複数の爆弾特性が装備されています。";
                    return false;
                }
                restoredEquipped = entry.type;
            }
            restored.Add(entry.type, entry.state);
        }

        foreach (var type in catalog.Keys)
            if (!restored.ContainsKey(type)) restored.Add(type, State.Locked);

        states = restored;
        equipped = restoredEquipped;
        error = null;
        return true;
    }
}