namespace _06PTASK01_Gervasio_NhylCyrus_BSIT503

{
    public partial class View : Form
    {
        private ViewProduct viewProduct;

        public View()
        {
            InitializeComponent();

            viewProduct = new ViewProduct();
        }

        private void productBtn_Click(object sender, EventArgs e)
        {


            

            viewProduct.ShowDialog();
        }

        private void orderBtn_Click(object sender, EventArgs e)
        {


            ViewOrder viewOrder = new ViewOrder(viewProduct);
            viewOrder.ShowDialog();
        }
    }
}
