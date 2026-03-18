using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem.Android;
using UnityEngine.UIElements;


public class MainMenuController : MonoBehaviour

{
    public VisualElement ui;
    public Button button1; 

    public Button buttons;

    public Button DRT; 

    /// <summary>
    /// Grabs the root visual element from the UIDocument before other
    /// lifecycle methods run.
    /// </summary>
    private void Awake()
    {
    ui = GetComponent<UIDocument>().rootVisualElement;

    }

    /// <summary>
    /// Queries the menu buttons by name and registers their click handlers.
    /// </summary>
    private void OnEnable()
    {
    button1 = ui.Q<Button>("nextMenu");
    button1.clicked += nextMenu;

    DRT = ui.Q<Button>("secondButton");
    DRT.clicked += drt;
    }

    /// <summary>
    /// Loads the Numerical Operations Test scene.
    /// </summary>
    private void nextMenu()
    {
        SceneManager.LoadScene("Numerical Operations Test");
    }

    /// <summary>
    /// Loads the Digit Recognition Test scene.
    /// </summary>
    private void drt()
    {
        SceneManager.LoadScene("Digit Recognition Test");
    }


}
