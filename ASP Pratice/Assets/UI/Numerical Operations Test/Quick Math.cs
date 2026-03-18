using System;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class NOTGame : MonoBehaviour
{
    [SerializeField] GameOverScript gm;
    public VisualElement ui;

    public TextField answers;

    public Label question;

    public Label time;

    public Label re;

    int correctAnswer;

    //my countdown timer

    int questionNum;

    float timeLeft = 60f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    /// <summary>
    /// Called when the MonoBehaviour is enabled. Kicks off the Init coroutine
    /// to ensure the UI document is ready before querying elements.
    /// </summary>
    private void OnEnable()
    {
       StartCoroutine(Init());
    }

    /// <summary>
    /// Waits one frame so the UIDocument is fully loaded, then queries all UI
    /// elements, registers the keyboard input callback, and starts the game loop.
    /// </summary>
    private IEnumerator Init()
    {
           Debug.Log("Init started");
    yield return null;
    Debug.Log("Init after yield");

    ui = GetComponent<UIDocument>().rootVisualElement;
    Debug.Log("OnEnable called on " + gameObject.name);
    Debug.Log("ui is null: " + (ui == null));

        answers = ui.Q<TextField>("newAnswers");
        answers.SetValueWithoutNotify(" ");
        answers.RegisterCallback<KeyDownEvent>(evt =>
        {
            bool isNumber = char.IsDigit(evt.character);
            bool isEnter = evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter;

            if (isEnter)
            {
                checkAnswers();
                answers.SetValueWithoutNotify(" ");
                return;
            }

            // Block any non-numeric key from being entered into the field
            if (!isNumber)
            {
                evt.StopImmediatePropagation();
            }
        }, TrickleDown.TrickleDown );


         question = ui.Q<Label>("Question");
         time = ui.Q<Label>("timeLeft");
         time.text = "60";

         re = ui.Q<Label>("remaining");
         re.text = "1 / 100";
         questionNum = 0;
         Debug.Log("About to start TimerCoroutine");
        StartCoroutine(TimerCoroutine());
        generateQuestion();
    }

    /// <summary>
    /// Counts down from 60 seconds, updating the timer label every 5 seconds.
    /// Ends the game when time reaches zero.
    /// </summary>
    IEnumerator TimerCoroutine() {
        timeLeft = 60f;
    int lastDisplayed = 60;
    time.text = "60";

    while (timeLeft > 0) {
        timeLeft -= Time.deltaTime;
        yield return null;

        int current = Mathf.CeilToInt(timeLeft);
        if (current <= lastDisplayed - 5) {
            lastDisplayed = current - (current % 5); // snap to nearest 5
            time.text = lastDisplayed.ToString();
            Debug.Log(lastDisplayed);
        }
    }
    TimerEnded();
    }

    /// <summary>
    /// Activates the game over screen when the timer expires.
    /// </summary>
   void TimerEnded() {
    gm.gameObject.SetActive(true);
}

    /// <summary>
    /// Parses the player's text input and compares it to the correct answer.
    /// Increments the score on a correct answer or records the wrong answer.
    /// Also ends the game early if the player has answered all 100 questions.
    /// </summary>
    private void checkAnswers()
    {

        int.TryParse( answers.value, out int result);
        if(result == correctAnswer)
        {
            gm.score++;
        }
        else
        {
           gm.wrongAnswers.Add( questionNum +" : " + question.text + " = " + correctAnswer + " Your answer : " + result);
        }
        //before the next question is generated check to see if the game has finished
        if(questionNum >= 100)
        {
                TimerEnded();
            }
        generateQuestion();
        re.text = questionNum + " / 100";
    }


    /// <summary>
    /// Randomly selects one of the four operations (+, -, x, ÷) and delegates
    /// to the corresponding question generator method.
    /// </summary>
    private void generateQuestion()
    {
        questionNum++;
        int roll = Random.Range(0,4);
        switch (roll)
        {
            case 1:
                {
                    genAddtionQuestion();
                    break;
                }
            case 2:
                {
                    genSubtrationQuestion();
                    break;
                }
            case 3:
                {
                    genMultiplicationQuestion();
                    break;
                }
                case 0:
                {
                    genDivisionQuestion();
                    break;
                }
        }
    }

    /// <summary>
    /// Generates a random addition question with two numbers between 1 and 100.
    /// </summary>
    private void genAddtionQuestion()
    {
        int num1 = Random.Range(1,101);
        int num2 = Random.Range(1,101);

        question.text = num1 + " + " + num2;
        correctAnswer = num1 + num2;

    }

    /// <summary>
    /// Generates a random subtraction question. num2 is always less than num1
    /// so the answer is never negative.
    /// </summary>
    private void genSubtrationQuestion()
    {
        int num1 = Random.Range(1,101);
        int num2 = Random.Range(1,num1);

        question.text = num1 + " - " + num2;
        correctAnswer = num1 - num2;
    }

    /// <summary>
    /// Generates a random multiplication question with two numbers between 1 and 19.
    /// </summary>
    private void genMultiplicationQuestion(){
        int num1 = Random.Range(1,20);
        int num2 = Random.Range(1,20);

        question.text = num1 + " x " + num2;
        correctAnswer = num1 * num2;
    }

    /// <summary>
    /// Generates a division question that always divides evenly. Multiplies two
    /// random numbers first, then presents the product divided by one of them.
    /// </summary>
    private void genDivisionQuestion()
    {
        int num1 = Random.Range(1,20);
        int num2 = Random.Range(1,20);

        int i = num1 * num2;
        question.text = i + " ÷ " + num1;
        correctAnswer = num2;
    }

    /// <summary>
    /// Unregisters the keyboard callback when this object is disabled to prevent
    /// duplicate event listeners if the object is re-enabled.
    /// </summary>
    private void OnDisable()
{
    answers?.UnregisterCallback<KeyDownEvent>(evt => { });
}

    /// <summary>
    /// Listens for the Escape key each frame and returns to the main menu if pressed.
    /// </summary>
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame) {
            Debug.Log("Exited to main menu");
        SceneManager.LoadScene("Main Menu");
        }
    }


}
