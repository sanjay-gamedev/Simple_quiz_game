using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Quiz question", fileName ="New question")]
public class QuestionScript : ScriptableObject
{
  [TextArea(2,6)]
  [SerializeField]String question = "Enter your question here";
  [SerializeField]String[] answer = new string[4]; 
  [SerializeField] int CorrectAnswerIndex;

  public String GetQuestions()
  {
    return question;
   }

   public String Getanswer(int index){
    return answer[index];

   }

   public int GetCorrectAnswerIndex(){
    return CorrectAnswerIndex;
   }
}
