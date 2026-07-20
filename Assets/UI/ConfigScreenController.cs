using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class ConfigScreenController : MonoBehaviour
{
    private Button m_BackBtn;

    private Button m_ModeAutoBtn;
    private Button m_ModeManualBtn;

    private Slider m_BrightnessSlider;
    private Label m_BrightnessValueLabel;

    private Toggle m_StatsToggle;
    private Toggle m_HeatmapToggle;

    private Button m_UnitMetricBtn;
    private Button m_UnitImperialBtn;

    private Button m_LangEsBtn;
    private Button m_LangEnBtn;
    private Button m_LangPtBtn;

    private Label m_GyroXLabel;
    private Label m_GyroYLabel;
    private Label m_GyroZLabel;
    private Button m_RecalibrateBtn;

    private AppNavigationManager m_NavigationManager;

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        m_BackBtn = root.Q<Button>("btn-back-menu");
        m_ModeAutoBtn = root.Q<Button>("btn-mode-auto");
        m_ModeManualBtn = root.Q<Button>("btn-mode-manual");
        m_BrightnessSlider = root.Q<Slider>("slider-brightness");
        m_BrightnessValueLabel = root.Q<Label>("label-brightness-value");
        m_StatsToggle = root.Q<Toggle>("toggle-stats");
        m_HeatmapToggle = root.Q<Toggle>("toggle-heatmap");
        m_UnitMetricBtn = root.Q<Button>("btn-unit-metric");
        m_UnitImperialBtn = root.Q<Button>("btn-unit-imperial");
        m_LangEsBtn = root.Q<Button>("btn-lang-es");
        m_LangEnBtn = root.Q<Button>("btn-lang-en");
        m_LangPtBtn = root.Q<Button>("btn-lang-pt");
        m_GyroXLabel = root.Q<Label>("label-gyro-x");
        m_GyroYLabel = root.Q<Label>("label-gyro-y");
        m_GyroZLabel = root.Q<Label>("label-gyro-z");
        m_RecalibrateBtn = root.Q<Button>("btn-recalibrate");

        m_NavigationManager = FindAnyObjectByType<AppNavigationManager>();

        if (m_BackBtn != null) m_BackBtn.clicked += OnBackClicked;

        if (m_ModeAutoBtn != null) m_ModeAutoBtn.clicked += () => SetActiveSegment(m_ModeAutoBtn, m_ModeManualBtn);
        if (m_ModeManualBtn != null) m_ModeManualBtn.clicked += () => SetActiveSegment(m_ModeManualBtn, m_ModeAutoBtn);

        if (m_UnitMetricBtn != null) m_UnitMetricBtn.clicked += () => SetActiveSegment(m_UnitMetricBtn, m_UnitImperialBtn);
        if (m_UnitImperialBtn != null) m_UnitImperialBtn.clicked += () => SetActiveSegment(m_UnitImperialBtn, m_UnitMetricBtn);

        if (m_LangEsBtn != null) m_LangEsBtn.clicked += () => SetActiveLanguage(m_LangEsBtn);
        if (m_LangEnBtn != null) m_LangEnBtn.clicked += () => SetActiveLanguage(m_LangEnBtn);
        if (m_LangPtBtn != null) m_LangPtBtn.clicked += () => SetActiveLanguage(m_LangPtBtn);

        if (m_BrightnessSlider != null)
        {
            m_BrightnessSlider.RegisterValueChangedCallback(evt =>
            {
                if (m_BrightnessValueLabel != null)
                    m_BrightnessValueLabel.text = Mathf.RoundToInt(evt.newValue) + "%";
            });
        }

        if (m_RecalibrateBtn != null) m_RecalibrateBtn.clicked += OnRecalibrateClicked;

        // Activar giroscopio del dispositivo
        if (SystemInfo.supportsGyroscope)
        {
            Input.gyro.enabled = true;
        }
    }

    private void Update()
    {
        if (!SystemInfo.supportsGyroscope) return;

        Quaternion attitude = Input.gyro.attitude;
        Vector3 euler = attitude.eulerAngles;

        if (m_GyroXLabel != null) m_GyroXLabel.text = euler.x.ToString("F2") + "°";
        if (m_GyroYLabel != null) m_GyroYLabel.text = euler.y.ToString("F2") + "°";
        if (m_GyroZLabel != null) m_GyroZLabel.text = euler.z.ToString("F2") + "°";
    }

    private void OnDisable()
    {
        if (m_BackBtn != null) m_BackBtn.clicked -= OnBackClicked;
        if (m_RecalibrateBtn != null) m_RecalibrateBtn.clicked -= OnRecalibrateClicked;
    }

    private void OnBackClicked()
    {
        if (m_NavigationManager != null)
        {
            m_NavigationManager.ShowMainMenu();
        }
    }

    private void OnRecalibrateClicked()
    {
        Debug.Log("Recalibrando sensor de giroscopio...");
        // Futura lógica de recalibración
    }

    private void SetActiveSegment(Button active, Button inactive)
    {
        active.AddToClassList("segmented-btn-active");
        inactive.RemoveFromClassList("segmented-btn-active");
    }

    private void SetActiveLanguage(Button active)
    {
        m_LangEsBtn.RemoveFromClassList("segmented-btn-active");
        m_LangEnBtn.RemoveFromClassList("segmented-btn-active");
        m_LangPtBtn.RemoveFromClassList("segmented-btn-active");
        active.AddToClassList("segmented-btn-active");
    }
}
