using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ShoeStore
{
    public partial class ProductEditForm : Form
    {
        private ShoeStoreEntities db = new ShoeStoreEntities();
        private int? productId;
        private string currentImagePath;
        private static bool isFormOpen = false;
        private Image currentImage; // храним копию картинки

        public ProductEditForm(int? id)
        {
            if (isFormOpen)
            {
                MessageBox.Show("Форма редактирования уже открыта!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            InitializeComponent();
            productId = id;
            isFormOpen = true;
            this.FormClosed += (s, e) =>
            {
                // Освобождаем картинку при закрытии
                if (currentImage != null)
                {
                    currentImage.Dispose();
                    currentImage = null;
                }
                isFormOpen = false;
            };

            LoadComboBoxes();

            if (id.HasValue)
            {
                this.Text = "Редактирование товара";
                LoadProductData(id.Value);
            }
            else
            {
                this.Text = "Добавление товара";
            }
        }

        private void LoadComboBoxes()
        {
            comboCategory.DataSource = db.Categories.ToList();
            comboCategory.DisplayMember = "Name";
            comboCategory.ValueMember = "Id";

            comboManufacturer.DataSource = db.Manufacturers.ToList();
            comboManufacturer.DisplayMember = "Name";
            comboManufacturer.ValueMember = "Id";

            comboSupplier.DataSource = db.Suppliers.ToList();
            comboSupplier.DisplayMember = "Name";
            comboSupplier.ValueMember = "Id";
        }

        private void LoadProductData(int id)
        {
            var p = db.Products.Find(id);
            if (p == null) return;

            txtName.Text = p.Name;
            comboCategory.SelectedValue = p.CategoryId;
            txtDescription.Text = p.Description;
            comboManufacturer.SelectedValue = p.ManufacturerId;
            comboSupplier.SelectedValue = p.SupplierId;
            txtPrice.Text = p.Price.ToString();
            txtUnit.Text = p.Unit;
            txtQuantity.Text = p.Quantity.ToString();
            txtDiscount.Text = (p.Discount ?? 0).ToString();
            currentImagePath = p.ImagePath;

            LoadImageToPictureBox();
        }

        private void LoadImageToPictureBox()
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                { MessageBox.Show("Введите наименование!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (!decimal.TryParse(txtPrice.Text, out decimal price) || price < 0)
                { MessageBox.Show("Цена должна быть положительным числом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
                { MessageBox.Show("Количество должно быть целым неотрицательным числом!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (!int.TryParse(txtDiscount.Text, out int discount) || discount < 0 || discount > 100)
                { MessageBox.Show("Скидка должна быть от 0 до 100!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                Products product;
                if (productId.HasValue)
                    product = db.Products.Find(productId.Value);
                else
                    product = new Products();

                product.Name = txtName.Text;
                product.CategoryId = (int)comboCategory.SelectedValue;
                product.Description = txtDescription.Text;
                product.ManufacturerId = (int)comboManufacturer.SelectedValue;
                product.SupplierId = (int)comboSupplier.SelectedValue;
                product.Price = price;
                product.Unit = txtUnit.Text;
                product.Quantity = quantity;
                product.Discount = discount;
                product.ImagePath = currentImagePath;

                if (!productId.HasValue)
                    db.Products.Add(product);

                db.SaveChanges();
                MessageBox.Show("Сохранено!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLoadImage_Click_1(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        if (!Directory.Exists("Images"))
                            Directory.CreateDirectory("Images");

                        string fileName = $"Images/product_{DateTime.Now.Ticks}.jpg";

                        // Освобождаем текущие картинки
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

                        // Загружаем и сохраняем новую картинку
                        using (var originalImage = Image.FromFile(ofd.FileName))
                        {
                            using (var resized = new Bitmap(originalImage, new Size(300, 200)))
                            {
                                // Удаляем старый файл
                                if (!string.IsNullOrEmpty(currentImagePath) && File.Exists(currentImagePath))
                                {
                                    File.Delete(currentImagePath);
                                }
                                resized.Save(fileName, System.Drawing.Imaging.ImageFormat.Jpeg);
                            }
                        }

                        currentImagePath = fileName;

                        // Загружаем новую картинку в PictureBox
                        using (var fs = new FileStream(fileName, FileMode.Open, FileAccess.Read))
                        {
                            currentImage = Image.FromStream(fs);
                            pictureBox1.Image = (Image)currentImage.Clone();
                        }

                        MessageBox.Show("Фото загружено!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка загрузки фото: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!productId.HasValue) return;

            if (db.Orders.Any(o => o.ProductId == productId.Value))
            {
                MessageBox.Show("Нельзя удалить товар, который есть в заказах!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Удалить товар?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                var product = db.Products.Find(productId.Value);

                // Освобождаем картинку перед удалением файла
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

                if (!string.IsNullOrEmpty(product.ImagePath) && File.Exists(product.ImagePath))
                {
                    File.Delete(product.ImagePath);
                }

                db.Products.Remove(product);
                db.SaveChanges();
                MessageBox.Show("Товар удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }
    }
}