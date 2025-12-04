using System.Windows.Forms;

namespace CS_330_Mark_Donnadio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        List<QuizQuestion> questions = new List<QuizQuestion>();

        private void LoadQuestions(string filePath)
        {
            foreach (var line in File.ReadAllLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // Split by comma
                var parts = line.Split(',');

                // Expecting exactly 6 values per line
                if (parts.Length != 6)
                    continue; // or show error

                QuizQuestion q = new QuizQuestion
                {
                    QuestionText = parts[0],
                    Answers = new string[]
                    {
                parts[1],
                parts[2],
                parts[3],
                parts[4]
                    },
                    CorrectAnswer = int.Parse(parts[5]) // 1–4
                };

                questions.Add(q);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtQuestion.Location = new Point(0, 0);

            // Create panel (or do this in Designer)
            FlowLayoutPanel flp = new FlowLayoutPanel();
            flp.FlowDirection = FlowDirection.TopDown;
            flp.WrapContents = false;
            flp.AutoSize = true;
            flp.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            // Add controls
            flp.Controls.Add(rdoAnswer1);
            flp.Controls.Add(rdoAnswer2);
            flp.Controls.Add(rdoAnswer3);
            flp.Controls.Add(rdoAnswer4);

            this.Controls.Add(flp);

            // ---- Center vertically + align left ----
            int y = (this.ClientSize.Height - flp.Height) / 2;
            flp.Location = new Point(0, y);   // left aligned at X=0
                                              // --- Center btnSubmit at bottom ---
            btnSubmit.Anchor = AnchorStyles.Bottom;
            btnSubmit.Location = new Point(
                (this.ClientSize.Width - btnSubmit.Width) / 2,    // center X
                this.ClientSize.Height - btnSubmit.Height - 10    // bottom padding
            );

            // --- Right-align btnNext at bottom ---
            btnNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnNext.Location = new Point(
                this.ClientSize.Width - btnNext.Width - 10,       // right padding
                this.ClientSize.Height - btnNext.Height - 10      // bottom padding
            );

            LoadQuestions("C:\\Users\\Seniors\\source\\repos\\CS_330_Mark_Donnadio\\quizquestions.txt");
            DisplayQuestion(0);
        }
        int currentQuestionIndex = 0;
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentQuestionIndex < questions.Count - 1)
            {
                currentQuestionIndex++;
                DisplayQuestion(currentQuestionIndex);
            }
            else
            {
                MessageBox.Show("No more questions!");
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            int selected = -1;

            if (rdoAnswer1.Checked) selected = 1;
            if (rdoAnswer2.Checked) selected = 2;
            if (rdoAnswer3.Checked) selected = 3;
            if (rdoAnswer4.Checked) selected = 4;

            if (selected == -1)
            {
                MessageBox.Show("Please select an answer.");
                return;
            }

            var q = questions[currentQuestionIndex];

            if (selected == q.CorrectAnswer)
                MessageBox.Show("Correct!");
            else
                MessageBox.Show($"Incorrect. The correct answer was {q.CorrectAnswer}.");
        }

        private void rdoAnswer1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdoAnswer2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdoAnswer3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rdoAnswer4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void DisplayQuestion(int index)
        {
            if (index < 0 || index >= questions.Count)
                return;

            var q = questions[index];

            txtQuestion.Text = q.QuestionText;
            rdoAnswer1.Text = q.Answers[0];
            rdoAnswer2.Text = q.Answers[1];
            rdoAnswer3.Text = q.Answers[2];
            rdoAnswer4.Text = q.Answers[3];

            // Clear previous selections
            rdoAnswer1.Checked = false;
            rdoAnswer2.Checked = false;
            rdoAnswer3.Checked = false;
            rdoAnswer4.Checked = false;
        }

    }
    public class QuizQuestion
    {
        public string? QuestionText { get; set; }
        public string[]? Answers { get; set; }
        public int CorrectAnswer { get; set; }
    }
}

