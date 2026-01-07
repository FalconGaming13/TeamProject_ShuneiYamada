using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OptionPageManager : MonoBehaviour
{
    [SerializeField] private GameObject optionPanel;
    [SerializeField] private GameObject pausePanel;

    void Start()
    {
        SetPanelActive(optionPanel, false);
        SetPanelActive(pausePanel, false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Escape pressed");

            if (pausePanel == null || optionPanel == null)
            {
                Debug.LogWarning("OptionPanel or PausePanel is not assigned!");
                return;
            }

            if (!pausePanel.activeSelf)
            {
                Debug.Log("Enabling PausePanel");
                SetPanelActive(pausePanel, true);
            }
            else
            {
                Debug.Log("Disabling PausePanel and OptionPanel");
                SetPanelActive(pausePanel, false);
                SetPanelActive(optionPanel, false);
            }
        }
    }

    private void SetPanelActive(GameObject panel, bool isActive)
    {
        if (panel != null)
        {
            panel.SetActive(isActive);
        }
    }
}
