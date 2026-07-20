/*
2026-07-14 AI-Tag
This was created with the help of Assistant, a Unity Artificial Intelligence product.
*/
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof(UIDocument))]
public class SplashScreenController : MonoBehaviour
{
    private VisualElement m_ProgressBarFill;
    private Label m_ProgressText;
    private ScrollView m_LogScroll;
    private Button m_StartBtn;

    private List<string> m_LogLines = new List<string>()
    {
        "SISTEMA AR - INICIALIZANDO MÓDULOS...",
        "CONECTANDO CON SATÉLITE FIFA 2026... OK",
        "DESCARGANDO DATOS DE SEDES (USA-CAN-MEX)...",
        "SINCRO DE CÁMARA Y SENSORES DE PROFUNDIDAD AR...",
        "REALTIME MATCH PROTOCOLS... ACTIVADOS"
    };

    private void OnEnable()
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        m_ProgressBarFill = root.Q<VisualElement>("progress-bar-fill");
        m_ProgressText = root.Q<Label>("progress-text");
        m_LogScroll = root.Q<ScrollView>("log-scroll");
        m_StartBtn = root.Q<Button>("start-btn");

        if (m_StartBtn != null)
        {
            m_StartBtn.clicked += OnStartClicked;
            m_StartBtn.SetEnabled(false); // Deshabilitado hasta terminar carga
        }

        if (m_LogScroll != null)
        {
            m_LogScroll.Clear();
        }

        StartCoroutine(SimulateLoading());
    }

    private IEnumerator SimulateLoading()
    {
        float progress = 0f;
        int logIndex = 0;

        while (progress < 1.0f)
        {
            progress += UnityEngine.Random.Range(0.08f, 0.18f);
            if (progress > 1f) progress = 1f;

            if (m_ProgressBarFill != null)
                m_ProgressBarFill.style.width = Length.Percent(progress * 100f);

            if (m_ProgressText != null)
                m_ProgressText.text = $"CARGANDO {(int)(progress * 100f)}%";

            if (logIndex < m_LogLines.Count && progress >= (float)logIndex / m_LogLines.Count)
            {
                AddLogLine(m_LogLines[logIndex]);
                logIndex++;
            }

            yield return new WaitForSeconds(UnityEngine.Random.Range(0.2f, 0.4f));
        }

        AddLogLine("SISTEMA AR LISTO. INICIAR SENSOR DE CÁMARA.");
        if (m_StartBtn != null)
        {
            m_StartBtn.SetEnabled(true);
        }
    }

    private void AddLogLine(string text)
    {
        if (m_LogScroll == null) return;

        Label label = new Label(text);
        label.AddToClassList("log-line");
        m_LogScroll.Add(label);

        // Desplaza el scroll automáticamente hacia abajo
        m_LogScroll.verticalScroller.value = m_LogScroll.verticalScroller.highValue;
    }

    private void OnStartClicked()
    {
        Debug.Log("¡Experiencia AR Iniciada!");
        
        // Find Navigation Manager and transition to Main Menu
        var navManager = FindAnyObjectByType<AppNavigationManager>();
        if (navManager != null)
        {
            navManager.ShowMainMenu();
        }
        else
        {
            Debug.LogWarning("No se encontró AppNavigationManager en la escena para realizar la transición.");
        }
    }
}
