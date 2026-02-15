namespace ProductAndSaleWindowFormHomework
{
    public partial class FrmProduct : Form
    {
        public FrmProduct()
        {
            InitializeComponent();
        }

        private void FrmProduct_Load(object sender, EventArgs e)
        {

        }

        private void productToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProductForm productfrom = new ProductForm();
            productfrom.ShowDialog();
        }

        private void saleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaleForm salefrom = new SaleForm();
            salefrom.ShowDialog();
        }
    }
}
