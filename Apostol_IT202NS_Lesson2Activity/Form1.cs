using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Apostol_IT202NS_Lesson2Activity
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Programs_ComboBox.Items.Add("Bachelor of Science in Architecture");
            Programs_ComboBox.Items.Add("Bachelor of Science in Aeronautical Engineering");
            Programs_ComboBox.Items.Add("Bachelor of Science in Civil Engineering");
            Programs_ComboBox.Items.Add("Bachelor of Science in Computer Engineering");
            Programs_ComboBox.Items.Add("Bachelor of Science in Electronics Engineering");
            Programs_ComboBox.Items.Add("Bachelor of Science in Electrical Engineering");
            Programs_ComboBox.Items.Add("Bachelor of Science in Industrial Engineering");
            Programs_ComboBox.Items.Add("Bachelor of Science in Mechanical Engineering");
            Programs_ComboBox.Items.Add("Bachelor of Engineering Technology");
        }

        private void Browse_Button_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();

            // Set file filter to image files
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Display the selected image in the PictureBox
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
            }
        }

        private void Submit_Button_Click(object sender, EventArgs e)
        {
            NumberIndex_ListBox.Items.Add(CourseNumber_TextBox.Text);
            CourseCode_ListBox.Items.Add(CourseCode_TextBox.Text);
            CourseDesc_ListBox.Items.Add(CourseDesc_TextBox.Text);
            UnitLecture_ListBox.Items.Add(UnitLecture_TextBox.Text);
            UnitLaboratory_ListBox.Items.Add(UnitLaboratory_TextBox.Text);
            CreditUnits_ListBox.Items.Add(CreditUnits_TextBox.Text);
            Time_ListBox.Items.Add(Time_TextBox.Text);
            Day_ListBox.Items.Add(Day_TextBox.Text);

            NumberUnits2_TextBox.Text = NumberUnits1_TextBox.Text;
            TotalTuitionFee2_TextBox.Text = TotalTuitionFee1_TextBox.Text;
            TotalMiscFee2_TextBox.Text = TotalMiscFee1_TextBox.Text;
            LaboratoryFee2_TextBox.Text = LaboratoryFee1_TextBox.Text;
            CiscoFee2_TextBox.Text = CiscoFee1_TextBox.Text;
            Booklet2_TextBox.Text = Booklet1_TextBox.Text;
            TuitionAndFee2_TextBox.Text = TuitionAndFee1_TextBox.Text;
        }

        private void NewOrCancel_Button_Click(object sender, EventArgs e)
        {
            StudentName_TextBox.Clear();
            Programs_ComboBox.SelectedIndex = -1;
            StudentNum_TextBox.Clear();
            YearLevel_TextBox.Clear();
            Scholar_TextBox.Clear();

            CourseNumber_TextBox.Clear();
            CourseCode_TextBox.Clear();
            CourseDesc_TextBox.Clear();
            UnitLecture_TextBox.Clear();
            UnitLaboratory_TextBox.Clear();
            Time_TextBox.Clear();
            Day_TextBox.Clear();

            CreditUnits_TextBox.Clear();
            NumberUnits1_TextBox.Clear();
            LaboratoryFee1_TextBox.Clear();
            TotalTuitionFee1_TextBox.Clear();
            TotalMiscFee1_TextBox.Clear();
            CiscoFee1_TextBox.Clear();
            Booklet1_TextBox.Clear();
            TuitionAndFee1_TextBox.Clear();

            TotalTuitionFee2_TextBox.Clear();
            TotalMiscFee2_TextBox.Clear();
            LaboratoryFee2_TextBox.Clear();
            CiscoFee2_TextBox.Clear();
            Booklet2_TextBox.Clear();
            TotalOtherSchoolFee_TextBox.Clear();
            NumberUnits2_TextBox.Clear();
            TuitionAndFee2_TextBox.Clear();
        }
    }
}
