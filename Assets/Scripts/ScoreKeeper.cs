using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreKeeper : MonoBehaviour
{
    int correctAnswers = 0;
    int questionsSeen = 0;

    // 🟢 Call this when the player answers correctly
    public void IncrementCorrectAnswers()
    {
        correctAnswers++;
    }

    // 🟢 Call this for every question answered (right or wrong)
    public void IncrementQuestionsSeen()
    {
        questionsSeen++;
    }

    // 🔎 Get number of correct answers
    public int GetCorrectAnswers()
    {
        return correctAnswers;
    }

    // 🔎 Get number of questions seen
    public int GetQuestionSeen()
    {
        return questionsSeen;
    }

    // ✅ Safely calculate score as percentage
    public int CalculateScore()
    {
        if (questionsSeen == 0)
            return 0; // No questions answered yet

        return Mathf.RoundToInt((float)correctAnswers / questionsSeen * 100);
    }

    // 🔄 Optional: Reset score when restarting quiz
    public void ResetScore()
    {
        correctAnswers = 0;
        questionsSeen = 0;
    }
}
