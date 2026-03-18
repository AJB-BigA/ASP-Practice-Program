using System;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameOverScript : MonoBehaviour
{

    public VisualElement ui;

    public Label scoreBoard; 

    public int score = 0; 

    public ListView listView; 

    public Button retry;

    public Button menu;

     public List<String> wrongAnswers = new List<String>();

    /// <summary>
    /// Kicks off the Init coroutine to ensure the UIDocument is ready
    /// before querying elements.
    /// </summary>
    void OnEnable()
    {
        StartCoroutine(Init());
    }

    /// <summary>
    /// Waits one frame so the UIDocument is fully loaded, then populates the
    /// results screen with the final score and wrong answers list, and wires
    /// up the retry and main menu buttons.
    /// </summary>
    private IEnumerator Init()
    {
        yield return null;
        ui = GetComponent<UIDocument>().rootVisualElement;

        listView = ui.Q<ListView>("wrongAnswers");
        builtList();
        scoreBoard = ui.Q<Label>("results");
        scoreBoard.text = score + " / 100";

        //build buttons
        retry = ui.Q<Button>("retryButton");
        retry.clicked += PlayAgain;

        menu = ui.Q<Button>("mainMenuButton");
        menu.clicked += MainMenu;
    }

    /// <summary>
    /// Configures the ListView to display each entry in the wrongAnswers list
    /// as a Label and forces a visual rebuild.
    /// </summary>
    public void builtList()
    {
        listView.itemsSource = wrongAnswers;

        listView.makeItem =()=> new Label();

        listView.bindItem = (element, index) => {
        var label = element as Label;
        label.text = wrongAnswers[index];
    };
        listView.fixedItemHeight = 40;
        listView.Rebuild();
    }

    /// <summary>
    /// Reloads the Numerical Operations Test scene so the player can try again.
    /// </summary>
     private void PlayAgain()
    {
        SceneManager.LoadScene("Numerical Operations Test");
    }

    /// <summary>
    /// Returns to the main menu scene.
    /// </summary>
    private void MainMenu()
    {
        SceneManager.LoadScene("Main Menu");
    }

    /// <summary>
    /// Listens for the Escape key each frame and returns to the main menu if pressed.
    /// </summary>
       void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame) {
        SceneManager.LoadScene("Main Menu");
    }
    }
}
