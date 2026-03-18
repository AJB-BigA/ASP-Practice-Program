using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;
using System.Collections;
using System.Linq;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;


public class DigitRecongn : MonoBehaviour
{
    [SerializeField] DigitRecognitionTestGG gm;
    [SerializeField] GameObject drt;
    public VisualElement ui;

    public TextField answers;

    public Label question;

    //remaining
    public Label re;

    int correctAnswer;

    //my countdown timer

    int questionNum;

    long upperRange;

    long lowerRange;

    int digit;

    bool answered;

    /// <summary>
    /// Resets game state, queries UI elements, registers the input callback,
    /// and kicks off the main game coroutine.
    /// </summary>
    private void OnEnable()
    {
      StartCoroutine(Init());
    }

    private IEnumerator Init()
    {
        yield return null;
        ui = GetComponent<UIDocument>().rootVisualElement;

        //set the variables
        questionNum = 1;
        upperRange = 999999;
        lowerRange = 99999;
        answered = false;

        answers = ui.Q<TextField>("newAnswers");
        answers.SetValueWithoutNotify(" ");
        answers.RegisterCallback<KeyDownEvent>(evt =>
        {
            bool isNumber = char.IsDigit(evt.character) || evt.keyCode == KeyCode.Backspace || evt.keyCode == KeyCode.Delete;
            bool isEnter = evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter ;

            if (isEnter)
            {
                CheckAnswers();
                answers.SetValueWithoutNotify(" ");
                return;
            }

            // Block any character that isn't a digit or a correction key
            if (!isNumber)
            {
                evt.StopImmediatePropagation();
            }

        }, TrickleDown.TrickleDown );



        question = ui.Q<Label>("Question");

         re = ui.Q<Label>("remaining");
         re.text = "1 / 20";

        //start the timer
         StartCoroutine(TimerCoroutine());
    }

    /// <summary>
    /// Main game loop. For each of the 20 questions it:
    /// 1. Generates a new number and hides the answer field for 5 seconds so
    ///    the player can study the number.
    /// 2. Reveals the answer field and gives the player 5 seconds to type
    ///    how many times the target digit appears.
    /// Calls GameOver() once all questions are done.
    /// </summary>
    IEnumerator TimerCoroutine() {
        while (questionNum <= 20) {
            GenerateQuestion();
            answers.style.display = DisplayStyle.None;

            // Show the number for 5 seconds before asking the question
            yield return new WaitForSeconds(5f);

            answered = false;
            answers.style.display = DisplayStyle.Flex;
            answers.Focus();
            question.text = "How many " + digit + "'s?";

            // Give the player up to 5 seconds to answer
            float elapsed = 0f;
        while (elapsed < 5f && !answered) {
            elapsed += Time.deltaTime;
            yield return null;
        }

        questionNum++;
        re.text = questionNum + " / 20";
        }
        GameOver();
    }

    /// <summary>
    /// Parses the player's answer and checks it against the correct digit count.
    /// Records wrong answers for the results screen, then flags the round as answered.
    /// </summary>
    private void CheckAnswers()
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
        answered = true;
    }

    /// <summary>
    /// Generates a random large number within the current difficulty range,
    /// picks a digit to count, and calculates the correct answer.
    /// </summary>
    private void GenerateQuestion()
    {
        CheckQuesionNumber();
        System.Random rng = new System.Random();
        long roll = (long)(rng.NextDouble() * (upperRange - lowerRange)) + lowerRange;
        PickDigit(roll);

        correctAnswer = CountDigits(roll, digit);
        question.text = roll + "";
    }

    /// <summary>
    /// Picks the digit the player must count. Has a 1-in-10 chance of choosing
    /// a completely random digit (1-8), otherwise picks a digit that already
    /// appears in the number to keep the question fair.
    /// </summary>
    private void PickDigit(long num)
    {
        int rare = Random.Range(1,10);
        if(rare == 1)
        {
            // Rare path: pick any digit regardless of whether it's in the number
            digit = Random.Range(1,9);
        }
        else
        {
        // Common path: sample a digit that is actually present in the number
        int random = Random.Range(1, 6);
        string number = num.ToString();
        digit = int.Parse(number[random].ToString());
        }
    }

    /// <summary>
    /// Scales up the number range at questions 5, 10, and 15 to increase difficulty
    /// as the player progresses.
    /// </summary>
    private void CheckQuesionNumber()
    {
        switch (questionNum)
        {
            case 5:
            lowerRange = 9999999;
            upperRange = 99999999;
            break;

            case 10:
            lowerRange = 999999999;
            upperRange = 9999999999;
            break;

            case 15:
            lowerRange = 99999999999;
            upperRange = 999999999999;
            break;

        }
    }

    /// <summary>
    /// Counts how many times digit <paramref name="d"/> appears in <paramref name="number"/>.
    /// </summary>
    private int CountDigits(long number, int d)
    {
        return number.ToString().Count(c => c == char.Parse(d.ToString()));
    }

    /// <summary>
    /// Activates the game over screen and hides the main game object.
    /// </summary>
    private void GameOver()
    {
        gm.gameObject.SetActive(true);
        drt.SetActive(false);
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