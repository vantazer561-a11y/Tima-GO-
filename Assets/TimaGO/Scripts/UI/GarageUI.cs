using System.Collections.Generic;
using TimaGO.Data;
using TimaGO.Save;
using UnityEngine;
using UnityEngine.UI;

namespace TimaGO.UI
{
    public sealed class GarageUI : MonoBehaviour
    {
        public List<CarData> cars = new List<CarData>();
        public Text nameText;
        public Text statsText;
        public Text coinsText;
        public Button selectButton;
        public Button buyButton;
        public Button upgradeSpeedButton;
        public Button upgradeAccelerationButton;
        public Button upgradeHandlingButton;
        public Button upgradeNitroButton;
        public Transform previewRoot;
        int index;

        void Start() => Refresh();
        void Update() { if (previewRoot != null) previewRoot.Rotate(Vector3.up, 18f * Time.deltaTime, Space.World); }
        public void Next() { if (cars.Count == 0) return; index = (index + 1) % cars.Count; Refresh(); }
        public void Previous() { if (cars.Count == 0) return; index = (index - 1 + cars.Count) % cars.Count; Refresh(); }
        public void SelectCurrent() { var c = Current; if (c == null || SaveManager.Instance == null || !SaveManager.Instance.IsCarUnlocked(c.id)) return; SaveManager.Instance.Data.selectedCarId = c.id; SaveManager.Instance.Save(); Refresh(); }
        public void BuyCurrent() { var c = Current; if (c != null) SaveManager.Instance?.TryBuyCar(c); Refresh(); }
        public void UpgradeTopSpeed() => Upgrade(u => u.topSpeed++);
        public void UpgradeAcceleration() => Upgrade(u => u.acceleration++);
        public void UpgradeHandling() => Upgrade(u => u.handling++);
        public void UpgradeNitro() => Upgrade(u => u.nitro++);

        void Upgrade(System.Action<CarUpgradeSave> apply)
        {
            var c = Current;
            if (c == null || SaveManager.Instance == null || !SaveManager.Instance.IsCarUnlocked(c.id)) return;
            if (SaveManager.Instance.Data.coins < 350) return;
            SaveManager.Instance.Data.coins -= 350;
            apply(SaveManager.Instance.GetUpgrade(c.id));
            SaveManager.Instance.Save();
            Refresh();
        }

        void Refresh()
        {
            var c = Current;
            var s = SaveManager.Instance;
            if (c == null || s == null) return;
            bool unlocked = s.IsCarUnlocked(c.id);
            var up = s.GetUpgrade(c.id);
            if (nameText != null) nameText.text = c.displayName;
            if (coinsText != null) coinsText.text = $"Coins: {s.Data.coins}";
            if (statsText != null) statsText.text = $"Speed: {c.MaxSpeedWithUpgrade(up.topSpeed):0} km/h\nAcceleration: {c.AccelerationWithUpgrade(up.acceleration):0.0}\nHandling: {c.HandlingWithUpgrade(up.handling):0.00}\nNitro: {c.NitroCapacityWithUpgrade(up.nitro):0.0}s";
            if (selectButton != null) selectButton.gameObject.SetActive(unlocked);
            if (buyButton != null) buyButton.gameObject.SetActive(!unlocked);
        }

        CarData Current => cars.Count == 0 ? null : cars[Mathf.Clamp(index, 0, cars.Count - 1)];
    }
}
