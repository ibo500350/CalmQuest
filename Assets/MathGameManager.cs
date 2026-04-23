using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class MathGameManager : MonoBehaviour
{
    public TextMeshProUGUI questionText;
    public Button[] answerButtons;

    int correctAnswer;

    void Start()
    {
        GenerateQuestion();
    }

    void GenerateQuestion()
    {
        // Reset all buttons
        foreach (Button button in answerButtons)
        {
            button.interactable = true;
            button.gameObject.SetActive(true);
        }

        int a = Random.Range(1, 10);
        int b = Random.Range(1, 10);

        // Randomly pick addition or subtraction
        bool isAddition = Random.value > 0.5f;

        if (isAddition)
        {
            correctAnswer = a + b;
            questionText.text = a + " + " + b + " = ?";
        }
        else
        {
            // Ensure a >= b so the answer is never negative
            if (a < b)
            {
                int temp = a;
                a = b;
                b = temp;
            }
            correctAnswer = a - b;
            questionText.text = a + " - " + b + " = ?";
        }

        // Build answer choices
        List<int> answers = new List<int>();
        answers.Add(correctAnswer);

        while (answers.Count < 3)
        {
            int wrong = correctAnswer + Random.Range(-5, 6);
            if (!answers.Contains(wrong) && wrong >= 0)
            {
                answers.Add(wrong);
            }
        }

        // Shuffle answers
        for (int i = 0; i < answers.Count; i++)
        {
            int temp = answers[i];
            int rand = Random.Range(i, answers.Count);
            answers[i] = answers[rand];
            answers[rand] = temp;
        }

        // Assign to buttons
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int index = i;
            answerButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = answers[i].ToString();
            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(() => CheckAnswer(answers[index]));
        }
    }

    void CheckAnswer(int selected)
    {
        if (selected == correctAnswer)
        {
            Debug.Log("Correct!");
            Invoke(nameof(GenerateQuestion), 1.2f);
        }
        else
        {
            Debug.Log("Wrong!");
            // Disable the clicked wrong button
            for (int i = 0; i < answerButtons.Length; i++)
            {
                var buttonText = answerButtons[i].GetComponentInChildren<TextMeshProUGUI>().text;
                if (buttonText == selected.ToString())
                {
                    answerButtons[i].interactable = false;
                }
            }
        }
    }
}