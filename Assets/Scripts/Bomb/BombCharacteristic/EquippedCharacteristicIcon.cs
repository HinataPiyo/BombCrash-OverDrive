using UnityEngine;

public class EquippedCharacteristicIcon : IconUI
{
    [SerializeField] BombCharacteristicSelectPanel panel;

    void Start()
    {
        panel.UpdateEquippedIcon();
    }
}