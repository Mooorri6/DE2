using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ShoeStore
{
    public partial class ProductCard : UserControl
    {
        public int ProductId { get; set; }
        private string currentImagePath;
        private Image currentImage;

        public ProductCard()
        {
            InitializeComponent();

            this.Click += ProductCard_Click;
            foreach (Control ctrl in this.Controls)
            {
                ctrl.Click += ProductCard_Click;
            }
        }

        private void ProductCard_Click(object sender, EventArgs e)
        {
            var parentForm = this.FindForm() as Form1;
            if (parentForm != null && parentForm.CurrentUserRole == "admin")
            {
                var editForm = new ProductEditForm(ProductId);
                editForm.FormClosed += (s, args) => parentForm.LoadProducts();
                editForm.ShowDialog();
            }
        }

        public void SetData(string name, string category, string description,
                            string manufacturer, string supplier, decimal price,
                            int quantity, int discount, string imagePath)
        {
            labelName.Text = name;
            labelCategory.Text = $"Категория: {category}";
            labelDescription.Text = description;
            labelManufacturer.Text = $"Производитель: {manufacturer}";
            labelSupplier.Text = $"Поставщик: {supplier}";
            labelQuantity.Text = $"Остаток: {quantity}";

            decimal finalPrice = price * (1 - discount / 100m);

            if (discount > 0)
            {
                labelOldPrice.Text = $"{price:C}";
                labelOldPrice.Font = new Font(labelOldPrice.Font, FontStyle.Strikeout);
                labelOldPrice.ForeColor = Color.Red;
                labelPrice.Text = $"{finalPrice:C}";
                labelPrice.ForeColor = Color.Black;
            }
            else
            {
                labelOldPrice.Text = "";
                labelPrice.Text = $"{price:C}";
            }

            currentImagePath = imagePath;
            LoadImage();
        }

        private void LoadImage()
        {
            try
            {
                // Освобождаем старую картинку
                if (currentImage != null)
                {
                    currentImage.Dispose();
                    currentImage = null;
                }
                if (pictureBox1.Image != null)
                {
                    pictureBox1.Image.Dispose();
                    pictureBox1.Image = null;
                }

                if (!string.IsNullOrEmpty(currentImagePath) && File.Exists(currentImagePath))
                {
                    // Загружаем через FileStream чтобы не блокировать файл
                    using (var fs = new FileStream(currentImagePath, FileMode.Open, FileAccess.Read))
                    {
                        currentImage = Image.FromStream(fs);
                        pictureBox1.Image = (Image)currentImage.Clone();
                    }
                }
                else
                {
                    if (File.Exists("picture.png"))
                    {
                        using (var fs = new FileStream("picture.png", FileMode.Open, FileAccess.Read))
                        {
                            currentImage = Image.FromStream(fs);
                            pictureBox1.Image = (Image)currentImage.Clone();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки фото: {ex.Message}");
                if (File.Exists("picture.png"))
                {
                    using (var fs = new FileStream("picture.png", FileMode.Open, FileAccess.Read))
                    {
                        pictureBox1.Image = Image.FromStream(fs);
                    }
                }
            }
        }
    }
}