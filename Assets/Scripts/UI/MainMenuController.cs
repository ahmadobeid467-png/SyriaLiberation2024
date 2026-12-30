using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SyriaLiberation.Core;

namespace SyriaLiberation.UI
{
    public class MainMenuController : MonoBehaviour
    {
        [Header("لوحات الواجهة")]
        public GameObject mainPanel;
        public GameObject missionsPanel;
        public GameObject mapPanel;
        public GameObject galleryPanel;
        public GameObject settingsPanel;
        public GameObject historicalInfoPanel;

        [Header("عناصر الإعدادات")]
        public Dropdown qualityDropdown;
        public Dropdown fpsDropdown;
        public Slider volumeSlider;
        public Slider sensitivitySlider;

        [Header("أسماء المشاهد")]
        public string gameSceneName = "World_Damascus_Core";

        private void Start()
        {
            ShowPanel(mainPanel);
            LoadSettingsToUI();
        }

        public void NewGame()
        {
            PlayerPrefs.SetInt("HasSave", 0);
            PlayerPrefs.Save();
            SceneManager.LoadScene(gameSceneName);
        }

        public void ContinueGame()
        {
            SceneManager.LoadScene(gameSceneName);
        }

        public void OpenMissions() => ShowPanel(missionsPanel);
        public void OpenMap() => ShowPanel(mapPanel);
        public void OpenGallery() => ShowPanel(galleryPanel);
        public void OpenSettings() => ShowPanel(settingsPanel);
        public void OpenHistoricalInfo() => ShowPanel(historicalInfoPanel);
        public void BackToMain() => ShowPanel(mainPanel);

        public void ApplyAndSaveSettings()
        {
            int quality = qualityDropdown != null ? qualityDropdown.value : 1;
            int fps = fpsDropdown != null ? (fpsDropdown.value == 0 ? 30 : fpsDropdown.value == 1 ? 40 : 60) : 40;
            float volume = volumeSlider != null ? volumeSlider.value : 0.8f;
            float sensitivity = sensitivitySlider != null ? sensitivitySlider.value : 1.0f;

            QualitySettings.SetQualityLevel(Mathf.Clamp(quality, 0, 2), true);
            Application.targetFrameRate = fps;
            AudioListener.volume = Mathf.Clamp01(volume);

            PlayerPrefs.SetInt("QualityLevel", quality);
            PlayerPrefs.SetInt("TargetFPS", fps);
            PlayerPrefs.SetFloat("MasterVolume", volume);
            PlayerPrefs.SetFloat("TouchSensitivity", sensitivity);
            PlayerPrefs.Save();
        }

        private void LoadSettingsToUI()
        {
            int quality = PlayerPrefs.GetInt("QualityLevel", 1);
            int fps = PlayerPrefs.GetInt("TargetFPS", 40);
            float volume = PlayerPrefs.GetFloat("MasterVolume", 0.8f);
            float sensitivity = PlayerPrefs.GetFloat("TouchSensitivity", 1.0f);

            if (qualityDropdown != null) qualityDropdown.value = Mathf.Clamp(quality, 0, 2);
            if (fpsDropdown != null) fpsDropdown.value = fps <= 30 ? 0 : (fps <= 40 ? 1 : 2);
            if (volumeSlider != null) volumeSlider.value = volume;
            if (sensitivitySlider != null) sensitivitySlider.value = sensitivity;
        }

        private void ShowPanel(GameObject target)
        {
            if (mainPanel) mainPanel.SetActive(target == mainPanel);
            if (missionsPanel) missionsPanel.SetActive(target == missionsPanel);
            if (mapPanel) mapPanel.SetActive(target == mapPanel);
            if (galleryPanel) galleryPanel.SetActive(target == galleryPanel);
            if (settingsPanel) settingsPanel.SetActive(target == settingsPanel);
            if (historicalInfoPanel) historicalInfoPanel.SetActive(target == historicalInfoPanel);
        }
    }
}
