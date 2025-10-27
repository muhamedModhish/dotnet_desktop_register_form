using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.IO;

namespace StudentRegistrationForm
{
    public partial class frmRegistration : Form
    {

        public frmRegistration()
        {
            InitializeComponent();
            cmbCountry.Items.Add("Yemen");
            cmbCountry.Items.Add("Egypt");
            cmbCountry.Items.Add("Oman");
            cmbCountry.Items.Add("Qatar");
            cmbCountry.Items.Add("Palestine");
            cmbCountry.Items.Add("Syria");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmRegistration_Load(object sender, EventArgs e)
        {

        }

        private void cmbCountry_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void SubmitData(object sender, EventArgs e)
        {
            //Validate Name
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required!", "Validation Error", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }
            // asem@asem.com
            String name = txtName.Text;
            //Validate Email (Basic Email Format Check)
            //if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            if (!Regex.IsMatch(txtEmail.Text, @"^[A-Za-z][A-Za-z0-9_-]+@[A-Za-z]+\.[A-Za-z]+$"))
            {
                MessageBox.Show("Entera valid email address!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }
            String email = txtEmail.Text;
            //Validate Password(Min 6 characters)
            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must beat least 6 characters!",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }
            String Password = txtPassword.Text;
            //Validate Gender Selection
            if(!rdoMale.Checked && !rdoFemale.Checked)
            {
                MessageBox.Show("Please select a gender!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            String gender = rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other";
            String brithdate = dtpBirthdate.Value.ToShortDateString();
            //Validate Country Selection
            if(cmbCountry.SelectedItem == null)
            {
                MessageBox.Show("Please select a country!", "Validaton Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCountry.Focus();
                return;
            }
            String country = cmbCountry.SelectedItem?.ToString() ?? "Not Selected";
            //Validate Favorite Color Selection
            if(lblSelectedColor.Text == "No Color Slected")
            {
                MessageBox.Show("Please select a your favorite color!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            String color = lblSelectedColor.Text.Replace("Selectetd Color:", "");//Extracting selected color Display result
            lblResult.Text = $"Name: {name}\nEmail:{email}\nGender:{gender}\n" 
                + $"Brithdate:{brithdate}\nCountry:{country}\nFavorite Color:{color}\nPassword:{Password}";

        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                lblSelectedColor.Text = $"Selected Color:{colorDialog.Color.Name}";

            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            //Clear text fildes
            txtName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            //Uncheck radio buttons
            rdoMale.Checked = false;
            rdoFemale.Checked = false;
            //Reset dropdown list selection
            cmbCountry.SelectedIndex = -1;
            //Reset Date Picker to current date
            dtpBirthdate.Value = DateTime.Now;
            //Reset favorite color label
            lblSelectedColor.Text = "No Color Selected";
            //Clear result lable
            lblResult.Text = "";
            //Set focus back to the first input field
            txtName.Focus();
            //Clear student picture
            picStudent.Image = null;
            //Set focus back to the first input filde
            txtName.Focus();

        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            //Crate an OpenFileDialog 
            OpenFileDialog openFileDialog = new OpenFileDialog();
            //Set file filters (Allow only image files)
            openFileDialog.Filter = "image Files|*.jpg;*.png;*.bmp;*.gif";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                //Disp;ay selected image in PictureBox
                picStudent.Image = Image.FromFile(openFileDialog.FileName);

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Validata fields before Saving
            if(string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please fill in at least Name and Email befor string!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //Perpare data in a structured text format
            string data = $"{txtName.Text}\n" + $"{txtEmail.Text}\n" + $"{txtPassword.Text}\n" + $"{(rdoMale.Checked ? "Male" : "Female")}\n" + $"{dtpBirthdate.Value.ToShortDateString()}\n" + $"{cmbCountry.SelectedItem?.ToString()}\n" + $"{lblSelectedColor.Text.Replace("Selected Color:", "")}\n" + $"{(picStudent.Image != null ? "Student_picture.jpg" : "NoImage")}\n";

            //Save to text file
            File.WriteAllText("student_data.txt", data);
            if(picStudent.Image != null)
            {
                picStudent.Image.Save("student_picture.jpg");
                MessageBox.Show("Data saved successsfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }


        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            //Check if file exiset 
            if (!File.Exists("Student_data.txt"))
            {
                MessageBox.Show("No saved data found!","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //Read all lines from the text file
            string[] lines = File.ReadAllLines("student_data.txt");
            //Ensur file has the expected number of lines
            if(lines.Length == 0)
            {
                MessageBox.Show("Saved data is incomplete or corrupted", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            //Populate from fildes
            txtName.Text = lines[0];
            txtEmail.Text = lines[1];
            txtPassword.Text = lines[2];

            if (lines[3] == "Male") rdoMale.Checked = true;
            else if (lines[3] == "Female") rdoFemale.Checked = true;
             
            dtpBirthdate.Value = DateTime.Parse(lines[4]);
            cmbCountry.SelectedItem = lines[5];
            lblSelectedColor.Text = "Selected Color:"+ lines[6];

            //Load image if available 
            if(File.Exists("student_picture.jpg") && lines[7] == "student_picture.jpg")
            {
                picStudent.Image = Image.FromFile("student_picture.jpg");
            }
            else
            {
                picStudent.Image = null;
            }
            MessageBox.Show("Data loaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
