using NUnit.Framework;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [SerializeField] GameObject gameScreen;
    [SerializeField] GameObject upgradeScreen;

    [SerializeField] Image healthBar;
    [SerializeField] Image shootCooldown;
    [SerializeField] Image dashCooldown;
    [SerializeField] TMP_Text progressText;

    [SerializeField] GameObject WinScreen;
    [SerializeField] GameObject LoseScreen;

    public static event Action ReturnToMainMenu;
   // dirty flag vars
    private float previousHealth = -1f;
    private float previousShootCD = -1f;
    private float previousDashCD = -1f;
    

    void Awake()
    {
        if (Instance != null)
        {
            if (Instance != this) Destroy(Instance);
        }
        Instance = this;
        PlayerController.UpdateHealth += UpdateHealth;
        GameManager.GameOver += GameEnd;
        DontDestroyOnLoad(gameObject);
    }
    private void OnEnable()
    {
        PlayerController.UpdateHealth += UpdateHealth;
    }

    private void OnDisable()
    {
        PlayerController.UpdateHealth -= UpdateHealth;
    }

    public void ResetUI()
    {
        
    }

    public void UpdateHealth(float fillAmount)
    {
        if (!Mathf.Approximately(previousHealth, fillAmount))
        {

            healthBar.fillAmount = fillAmount;
            previousHealth = fillAmount;
        }
    }

    public void UpdateShootCD(float fillAmount)
    {
        if (!Mathf.Approximately(previousShootCD, fillAmount)){
            shootCooldown.fillAmount = fillAmount;
            previousShootCD = fillAmount;
        }
       
    }

    public void UpdateDodgeCD(float fillAmount)
    {
        if (!Mathf.Approximately(previousDashCD, fillAmount))
        {
            dashCooldown.fillAmount = fillAmount;
            previousDashCD = fillAmount;
        }
        
    }

    public void UpdateProgress(int waves, int enemies, int bosses)
    {
        if (bosses == 0)
        {
            if (enemies == 0)
            {
                if (waves == 1) progressText.SetText("Survived level!");
                else progressText.SetText("Geese incoming...");
            }
            else progressText.SetText($"Waves remaining: {waves}\tEnemies left: {enemies}");
        }
            
        else if (bosses == 1) progressText.SetText("DEFEAT THE BOSS");
        else progressText.SetText("DEFEAT THE BOSSES");
    }

    public void UpgradeScreen(bool active)
    {
        upgradeScreen.SetActive(active);
        gameScreen.SetActive(!active);
    }

    public void GameEnd(bool win)
    {
        if (win) WinScreen.SetActive(true);
        else LoseScreen.SetActive(true);
    }
    public void MainMenu()
    {
        ReturnToMainMenu?.Invoke();
        Time.timeScale = 1;
        Destroy(gameObject);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}
