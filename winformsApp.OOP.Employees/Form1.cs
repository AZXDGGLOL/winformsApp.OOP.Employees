namespace winformsApp.OOP.Employees
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        abstract class Employee
        {
            public string Name { get; set; }

            public abstract double CalculateSalary();

            public void ShowInfo()
            {
                MessageBox.Show("ชื่อพนักงาน: " + Name);
            }
        }
        class PartTimeEmployee : Employee
        {
            public int Hours { get; set; }
            public double Rate { get; set; }

            public override double CalculateSalary()
            {
                return Hours * Rate;
            }
        }
        class FullTimeEmployee : Employee
        {
            private double monthlySalary;

            public double MonthlySalary
            {
                get { return monthlySalary; }
                set
                {
                    if (value > 0)
                        monthlySalary = value;
                }
            }

            public override double CalculateSalary()
            {
                return MonthlySalary;
            }
        }
   

        private void btnCalculate_Click_1(object sender, EventArgs e)
        {
            
                Employee emp;

                if (rdoFullTime.Checked)
                {
                    emp = new FullTimeEmployee()
                    {
                        Name = txtName.Text,
                        MonthlySalary = double.Parse(txtSalary.Text)
                    };
                }
                else
                {
                    emp = new PartTimeEmployee()
                    {
                        Name = txtName.Text,
                        Hours = int.Parse(txtHour.Text),
                        Rate = double.Parse(txtRate.Text)
                    };
                }

                double salary = emp.CalculateSalary(); // Polymorphism
                lblresult.Text = "เงินเดือน = " + salary.ToString("N2");
                

        }
    }
}
