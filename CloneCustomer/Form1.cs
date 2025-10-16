namespace CloneCustomer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private Customer customer = null!;

        private void Form1_Load(object sender, EventArgs e)
        {
            customer = new("John", "Mendez", "jmendez@msysco.com");
            lblCustomer.Text = customer.GetDisplayText();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private List<IDisplayable> MakeCopiesForDisplay(ICloneable obj, int copies)
        {

            List<IDisplayable> list = new();

            for (int i = 0; i < copies; i++)
            {
                IDisplayable o = (IDisplayable)obj.Clone();
                list.Add(o);
            }

            return list;
        }

        private void btnClone_Click(object sender, EventArgs e)
        {
            lstCustomers.Items.Clear();
            int number;
            if (Int32.TryParse(txtCopies.Text, out number))
            {
                CustomList<IDisplayable> list = new();
                List<IDisplayable> objects = MakeCopiesForDisplay(customer, number);

                foreach (IDisplayable o in objects)
                {
                    lstCustomers.Items.Add(o.GetDisplayText());
                }
            }
        }
    }
}