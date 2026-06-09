using TimaGO.Race;
using UnityEngine;
using UnityEngine.UI;

namespace TimaGO.UI
{
    public sealed class RaceUI : MonoBehaviour
    {
        public Text countdownText;
        public Text timerText;
        public Text resultText;
        public GameObject pausePanel;
        public GameObject finishPanel;

        void Start()
        {
            if (RaceManager.Instance == null) return;
            RaceManager.Instance.OnCountdown += HandleCountdown;
            RaceManager.Instance.OnRaceFinished += HandleFinish;
        }

        void OnDestroy()
        {
            if (RaceManager.Instance == null) return;
            RaceManager.Instance.OnCountdown -= HandleCountdown;
            RaceManager.Instance.OnRaceFinished -= HandleFinish;
        }

        void Update()
        {
            if (RaceManager.Instance != null && timerText != null) timerText.text = RaceManager.Instance.RaceTime.ToString("0.00");
        }

        void HandleCountdown(int value)
        {
            if (countdownText == null) return;
            countdownText.text = value <= 0 ? "GO!" : value.ToString();
            countdownText.gameObject.SetActive(true);
            if (value <= 0) Invoke(nameof(HideCountdown), 0.65f);
        }

        void HideCountdown()
        {
            if (countdownText != null) countdownText.gameObject.SetActive(false);
        }

        void HandleFinish(float time, int reward)
        {
            if (finishPanel != null) finishPanel.SetActive(true);
            if (resultText != null) resultText.text = $"FINISH\nTime: {time:0.00}\nReward: {reward} coins";
        }

        public void TogglePause()
        {
            bool pause = Time.timeScale > 0.5f;
            Time.timeScale = pause ? 0f : 1f;
            if (pausePanel != null) pausePanel.SetActive(pause);
        }
    }
}
