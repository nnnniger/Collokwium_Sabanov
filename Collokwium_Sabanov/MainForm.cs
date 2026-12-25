using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Collokwium_Sabanov
{
    public partial class MainForm : Form
    {
        string[] questionTexts =
        {
            "Сколько бит в одном байте?",
            "Какой язык программирования мы изучаем?",
            "Что такое цикл?",
            "Как объявить массив в C#?",
            "Что делает оператор if?"
        };

        string[] answer1 = { "8", "C#", "Повтор действий", "int[] a;", "Сравнение условия" };
        string[] answer2 = { "16", "Python", "Ошибка", "int a[];", "Вывод текста" };
        string[] answer3 = { "4", "Java", "Условие", "array int a;", "Объявление переменной" };

        int[] correctIndex = { 0, 0, 0, 2, 0 };



        int currentQuestion = 0;         
        int[] userAnswers = new int[5];

        public MainForm()
        {
            InitializeComponent();
            ResetAnswers();
            ShowQuestion(0);
        }


        void ResetAnswers()
        {
            for (int i = 0; i < userAnswers.Length; i++)
            {
                userAnswers[i] = -1;
            }
            currentQuestion = 0;
        }


        int GetSelectedAnswer()
        {
            if (radioAnswer1.Checked) return 0;
            if (radioAnswer2.Checked) return 1;
            if (radioAnswer3.Checked) return 2;
            return -1;
        }


        string GetAnswerText(int questionIndex, int answerIndex)
        {
            if (answerIndex == 0) return answer1[questionIndex];
            if (answerIndex == 1) return answer2[questionIndex];
            if (answerIndex == 2) return answer3[questionIndex];
            return "";
        }


        int CountCorrect()
        {
            int count = 0;
            for (int i = 0; i < questionTexts.Length; i++)
            {
                if (userAnswers[i] == correctIndex[i])
                {
                    count++;
                }
            }
            return count;
        }


        void ShowQuestion(int number)
        {
            labelProgress.Text = "Вопрос " + (number + 1) + " из " + questionTexts.Length;
            labelQuestion.Text = questionTexts[number];
            radioAnswer1.Text = answer1[number];
            radioAnswer2.Text = answer2[number];
            radioAnswer3.Text = answer3[number];

            radioAnswer1.Checked = false;
            radioAnswer2.Checked = false;
            radioAnswer3.Checked = false;
        }


        void ShowQuestionsScreen()
        {
            labelProgress.Visible = true;
            labelQuestion.Visible = true;
            radioAnswer1.Visible = true;
            radioAnswer2.Visible = true;
            radioAnswer3.Visible = true;
            buttonNext.Visible = true;

            labelScore.Visible = false;
            checkBoxOnlyMistakes.Visible = false;
            listViewResults.Visible = false;
            buttonRestart.Visible = false;
        }

        void ShowResultsScreen()
        {
            labelProgress.Visible = false;
            labelQuestion.Visible = false;
            radioAnswer1.Visible = false;
            radioAnswer2.Visible = false;
            radioAnswer3.Visible = false;
            buttonNext.Visible = false;

            labelScore.Visible = true;
            checkBoxOnlyMistakes.Visible = true;
            listViewResults.Visible = true;
            buttonRestart.Visible = true;
        }


        void FillResultsList()
        {
            listViewResults.Items.Clear();

            for (int i = 0; i < questionTexts.Length; i++)
            {
                bool isCorrect = (userAnswers[i] == correctIndex[i]);

                if (checkBoxOnlyMistakes.Checked && isCorrect)
                {
                    continue;
                }

                ListViewItem item = new ListViewItem((i + 1).ToString());
                item.SubItems.Add(GetAnswerText(i, userAnswers[i]));
                if (isCorrect)
                {
                    item.SubItems.Add("Верно");
                }
                else
                {
                    item.SubItems.Add("Неверно");
                }
                listViewResults.Items.Add(item);
            }

            labelScore.Text = "Правильных ответов: " + CountCorrect() + " из " + questionTexts.Length;
        }

        void ShowResults()
        {
            MessageBox.Show("Ваш результат " + CountCorrect() + " из " + questionTexts.Length,
                "Итог", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ShowResultsScreen();
            FillResultsList();
        }


        private void buttonNext_Click(object sender, EventArgs e)
        {
            int chosen = GetSelectedAnswer();

            if (chosen == -1)
            {
                MessageBox.Show("Сначала выберите один из вариантов ответа!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            userAnswers[currentQuestion] = chosen;
            currentQuestion++;

            if (currentQuestion < questionTexts.Length)
            {
                ShowQuestion(currentQuestion);
            }
            else
            {
                ShowResults();
            }
        }


        private void checkBoxOnlyMistakes_CheckedChanged(object sender, EventArgs e)
        {
            FillResultsList();
        }


        void RestartQuiz()
        {
            DialogResult answer = MessageBox.Show(
                "Начать тест заново? Текущие ответы будут сброшены.",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (answer == DialogResult.No)
            {
                return;
            }

            ResetAnswers();
            checkBoxOnlyMistakes.Checked = false;
            listViewResults.Items.Clear();
            ShowQuestionsScreen();
            ShowQuestion(0);
        }

        private void buttonRestart_Click(object sender, EventArgs e)
        {
            RestartQuiz();
        }

        private void menuStartNew_Click(object sender, EventArgs e)
        {
            RestartQuiz();
        }

        private void menuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Викторина — учебный проект.\nАвтор: nnnniger, группа {крови на рукаве}",
                "О программе", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

}