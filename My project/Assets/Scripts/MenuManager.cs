using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] List<GameObject> targets;
    [SerializeField] float spawnRate = 1.0f;
    [SerializeField] TMP_Text nameText;

    public int lives { get; private set; }
    [SerializeField] TextMeshProUGUI livesText;
    [SerializeField] TextMeshProUGUI gameOverText;
    [SerializeField] Animator levelSelectMenuAnim;
    [SerializeField] GameObject pauseMenu;
    [SerializeField] Button restartButton;

    public bool isGameActive;
    public bool isGamePaused;
    InputSystem_Actions controls;

    public void StartGame()
    {
        isGameActive = true;
        isGamePaused = false;
        StartCoroutine(SpawnTarget());
        lives = 4;
        UpdateLive();
        ShowName();
        controls = new InputSystem_Actions();
        controls.Enable();
        controls.Player.Pause.performed += PauseGame;
        levelSelectMenuAnim.SetBool("isLevelSelected", true);
    }

    IEnumerator SpawnTarget()
    {
        while (isGameActive)
        {
            Debug.Log("Entered in while");
            yield return new WaitForSeconds(spawnRate);
            int index = UnityEngine.Random.Range(0, targets.Count);
            int decide = UnityEngine.Random.Range(0, 2);
            if (decide == 1)
            {
                Instantiate(targets[index], GenerateSpawnPointForLeft(), Quaternion.Euler(0, 90, 0));
            }
            else
            {
                Instantiate(targets[index], GenerateSpawnPointForTop(), Quaternion.Euler(0, 180, 0));
            }
        }
    }

    public void GameOver()
    {
        gameOverText.gameObject.SetActive(true);
        restartButton.gameObject.SetActive(true);
        isGameActive = false;
    }
    public void UpdateLive()
    {
        lives -= 1;
        if (lives == 0)
        {
            GameOver();
        }
        livesText.text = $"Lives: {this.lives}";
    }
    void ShowName()
    {
        nameText.text = MenuSingleton.Instance.nickName;
    }
    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void PauseGame(InputAction.CallbackContext context)
    {
        isGamePaused = !isGamePaused;
        if (isGamePaused)
        {
            Time.timeScale = 0;
            pauseMenu.gameObject.SetActive(true);
        }
        else
        {
            Time.timeScale = 1;
            pauseMenu.gameObject.SetActive(false);
        }
    }
    Vector3 GenerateSpawnPointForLeft()
    {
        return new Vector3(-9, 2, UnityEngine.Random.Range(-4f, 4f));
    }
    Vector3 GenerateSpawnPointForTop()
    {
        return new Vector3(UnityEngine.Random.Range(-8f, 8f), 2, 5.1f);
    }
    private void OnDisable()
    {
        if (controls != null)
        {
            controls.Player.Pause.performed -= PauseGame;
            controls.Disable();
            controls.Dispose();
        }

    }
}