namespace _06PTASK01_Gervasio_NhylCyrus_BSIT503

{
    public partial class View : Form
    {
        public View()
        {
            InitializeComponent();
        }

        private void productBtn_Click(object sender, EventArgs e)
        {


            ViewProduct viewProduct = new ViewProduct();

            viewProduct.ShowDialog();
        }

        private void orderBtn_Click(object sender, EventArgs e)
        {
            

            ViewOrder viewOrder = new ViewOrder();

            viewOrder.ShowDialog();
        }
    }
}
