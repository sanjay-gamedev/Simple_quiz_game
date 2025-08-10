using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class Quiz : MonoBehaviour
{
    [Header("Questions")]
    [SerializeField] TextMeshProUGUI QuestionText;
    [SerializeField] List<QuestionScript> questions = new List<QuestionScript>();
    QuestionScript currentQuestion;

    [Header("Answers")]
    [SerializeField] GameObject[] answerButton;
    int correctAnswerIndex;
    bool hasAnsweredEarly = true;

    [Header("Button Colors")]
    [SerializeField] Sprite defaultAnswerSprite;
    [SerializeField] Sprite correctAnswerSprite;

    [Header("Timer")]
    [SerializeField] Image timerImage;
    Timer timer;

    [Header("Scoring")]
    [SerializeField] TextMeshProUGUI scoreText;
    ScoreKeeper scoreKeeper;

    [Header("ProgressBar")]
    [SerializeField] Slider progressBar;
    public bool isComplete;

    void Awake()
    {
        timer = FindObjectOfType<Timer>();
        scoreKeeper = FindObjectOfType<ScoreKeeper>();

        // Set total questions to progress bar
        progressBar.maxValue = questions.Count;
        progressBar.value = 0;
    }

    void Update()
    {
        timerImage.fillAmount = timer.fillFraction;

        if (timer.loadNextQuestion)
        {
            if (progressBar.value >= progressBar.maxValue)
            {
                isComplete = true;
            }

            hasAnsweredEarly = false;
            GetNextQuestion();
            timer.loadNextQuestion = false;
        }
        else if (!hasAnsweredEarly && !timer.isAnsweringQuestion)
        {
            DisplayAnswer(-1);
            SetButtonState(false);
        }
    }

    public void onAnswerSelected(int index)
    {
        hasAnsweredEarly = true;
        DisplayAnswer(index);
        SetButtonState(false);
        timer.CancelTimer();

        // Update score text
        scoreText.text = "Score: " + scoreKeeper.CalculateScore() + "%";

        // ✅ Update progress bar after answering
        progressBar.value = scoreKeeper.GetQuestionSeen();

        // ✅ Check completion

    }

    void DisplayAnswer(int index)
    {
        Image buttonImage;

        scoreKeeper.IncrementQuestionsSeen(); // Always increment question seen

        if (index == currentQuestion.GetCorrectAnswerIndex())
        {
            QuestionText.text = "Correct!";
            buttonImage = answerButton[index].GetComponent<Image>();
            buttonImage.sprite = correctAnswerSprite;
            scoreKeeper.IncrementCorrectAnswers();
        }
        else
        {
            correctAnswerIndex = currentQuestion.GetCorrectAnswerIndex();
            string correctAnswer = currentQuestion.Getanswer(correctAnswerIndex);
            QuestionText.text = "Sorry, the correct answer was:\n" + correctAnswer;

            buttonImage = answerButton[correctAnswerIndex].GetComponent<Image>();
            buttonImage.sprite = correctAnswerSprite;
        }
    }

    void GetNextQuestion()
    {
        SetButtonState(true);
        SetDefaultButtonSprites();

        if (questions.Count > 0)
        {
            GetRandomQuestion();
            DisplayQuestions();
        }
    }

    void GetRandomQuestion()
    {
        int index = Random.Range(0, questions.Count);
        currentQuestion = questions[index];

        questions.RemoveAt(index); // simpler than checking contains
    }

    void DisplayQuestions()
    {
        QuestionText.text = currentQuestion.GetQuestions();

        for (int i = 0; i < answerButton.Length; i++)
        {
            TextMeshProUGUI buttonText = answerButton[i].GetComponentInChildren<TextMeshProUGUI>();
            buttonText.text = currentQuestion.Getanswer(i);
        }
    }

    void SetButtonState(bool state)
    {
        foreach (GameObject buttonObj in answerButton)
        {
            Button button = buttonObj.GetComponent<Button>();
            button.interactable = state;
        }
    }

    void SetDefaultButtonSprites()
    {
        foreach (GameObject buttonObj in answerButton)
        {
            Image img = buttonObj.GetComponent<Image>();
            img.sprite = defaultAnswerSprite;
        }
    }
}
