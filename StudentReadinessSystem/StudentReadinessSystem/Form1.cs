namespace StudentReadinessSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            //Name = txtName
            //Age = txtAge
            //StudentNum = txtStudentNum
            //Year = cmbYear
            //Course = txtCourse

            int Age = int.Parse(txtAge.Text);
            int StudentNum = int.Parse(txtStudentNum.Text);
            string Name = txtName.Text;
            string Course = txtCourse.Text;
            int Year = cmbYear.SelectedIndex;

            bool Ready = false;

            try
            {
                if (Age >= 18)
                {
                    Ready = true;

                    //Display
                    rtxtDisplay.Text = "==== STUDENT READINESS ====\n" +
                        "Name: " + Name + "\n" +
                        "Age: " + Age + "\n" +
                        "Student Number: " + StudentNum + "\n" +
                        "Current Year: " + Year + "\n" +
                        "Current Course: " + Course + "\n" +
                        "Readiness: Ready";
                }
                else
                {
                    rtxtDisplay.Text = "You're not ready come back when your 18.";
                }

            }
            catch
            {
                MessageBox.Show("Invalid Input try again.");
            }
        }

        private void rtxtDisplay_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbYear_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
