namespace Lab4Payroll
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void employeeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Employee_Form_Info myEmployeeForm = new Employee_Form_Info();
            myEmployeeForm.Size = new Size(900, 500);
            myEmployeeForm.ShowDialog();
        }

        private void departmentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Dept_Form myDeptForm = new Dept_Form();
            myDeptForm.Size = new Size(900, 500);
            myDeptForm.ShowDialog();
        }

        private void outputPayStubToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PayEmployeeForm myEmployeeForm = new PayEmployeeForm();
            myEmployeeForm.Size = new Size(1000, 600);
            myEmployeeForm.ShowDialog();
        }

        private void positionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Position_Form myPositionForm = new Position_Form();
            myPositionForm.Size = new Size(800, 500);
            myPositionForm.ShowDialog();
        }

        private void qualificationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Qualification_Form myQualificationForm = new Qualification_Form();
            myQualificationForm.Size = new Size(800, 500);
            myQualificationForm.ShowDialog();
        }

        private void itemsPayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Items_Pay_Form myItemsPayForm = new Items_Pay_Form();
            myItemsPayForm.Size = new Size(800, 500);
            myItemsPayForm.ShowDialog();
        }
    }
}
