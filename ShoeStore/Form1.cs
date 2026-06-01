using System;
using System.Linq;
using System.Windows.Forms;
using System.Data.Entity;

namespace ShoeStore
{
    public partial class Form1 : Form
    {
        private ShoeStoreEntities db = new ShoeStoreEntities();
        public string CurrentUserRole { get; private set; }
        private int currentUserId;

        public Form1(string fullName, string role, int userId)
        {
            InitializeComponent();
            CurrentUserRole = role;
            currentUserId = userId;
            lblUser.Text = fullName;
            this.Text = $"Магазин обуви - {fullName} ({role})";

            txtSearch.Visible = (role == "manager" || role == "admin");
            comboFilterSupplier.Visible = (role == "manager" || role == "admin");
            comboSort.Visible = (role == "manager" || role == "admin");
            btnAddProduct.Visible = (role == "admin");
            btnOrders.Visible = (role == "manager" || role == "admin");

            LoadSuppliersFilter();
            LoadProducts();
        }

        private void LoadSuppliersFilter()
        {
            comboFilterSupplier.Items.Clear();
            comboFilterSupplier.Items.Add("Все поставщики");
            foreach (var s in db.Suppliers.ToList())
            {
                comboFilterSupplier.Items.Add(s.Name);
            }
            comboFilterSupplier.SelectedIndex = 0;

            comboSort.Items.Clear();
            comboSort.Items.Add("По умолчанию");
            comboSort.Items.Add("Количество (по возрастанию)");
            comboSort.Items.Add("Количество (по убыванию)");
            comboSort.SelectedIndex = 0;
        }

        public void LoadProducts()
        {
            try
            {
                flowLayoutPanel1.Controls.Clear();

                // 👇 ВАЖНО: обновляем данные из БД (принудительно)
                db = new ShoeStoreEntities();

                var products = db.Products
                    .Include(p => p.Categories)
                    .Include(p => p.Manufacturers)
                    .Include(p => p.Suppliers)
                    .ToList();

                // Поиск
                string searchText = txtSearch.Text.Trim().ToLower();
                if (!string.IsNullOrEmpty(searchText) && (CurrentUserRole == "manager" || CurrentUserRole == "admin"))
                {
                    products = products.Where(p =>
                        (p.Name != null && p.Name.ToLower().Contains(searchText)) ||
                        (p.Description != null && p.Description.ToLower().Contains(searchText)) ||
                        (p.Categories != null && p.Categories.Name != null && p.Categories.Name.ToLower().Contains(searchText)) ||
                        (p.Manufacturers != null && p.Manufacturers.Name != null && p.Manufacturers.Name.ToLower().Contains(searchText)) ||
                        (p.Suppliers != null && p.Suppliers.Name != null && p.Suppliers.Name.ToLower().Contains(searchText))
                    ).ToList();
                }

                // Фильтр
                if (comboFilterSupplier.SelectedIndex > 0 && (CurrentUserRole == "manager" || CurrentUserRole == "admin"))
                {
                    string supplierName = comboFilterSupplier.SelectedItem.ToString();
                    products = products.Where(p => p.Suppliers != null && p.Suppliers.Name == supplierName).ToList();
                }

                // Сортировка
                if (comboSort.SelectedIndex == 1 && (CurrentUserRole == "manager" || CurrentUserRole == "admin"))
                    products = products.OrderBy(p => p.Quantity).ToList();
                else if (comboSort.SelectedIndex == 2 && (CurrentUserRole == "manager" || CurrentUserRole == "admin"))
                    products = products.OrderByDescending(p => p.Quantity).ToList();

                foreach (var product in products)
                {
                    var card = new ProductCard();
                    card.ProductId = product.Id;

                    string categoryName = product.Categories?.Name ?? "Нет категории";
                    string manufacturerName = product.Manufacturers?.Name ?? "Нет производителя";
                    string supplierName = product.Suppliers?.Name ?? "Нет поставщика";

                    card.SetData(
                        product.Name,
                        categoryName,
                        product.Description,
                        manufacturerName,
                        supplierName,
                        product.Price,
                        product.Quantity,
                        product.Discount ?? 0,
                        product.ImagePath
                    );

                    int discount = product.Discount ?? 0;
                    int quantity = product.Quantity;

                    if (discount > 15)
                        card.BackColor = System.Drawing.Color.FromArgb(46, 139, 87);
                    else if (quantity == 0)
                        card.BackColor = System.Drawing.Color.LightBlue;

                    flowLayoutPanel1.Controls.Add(card);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        // 👇 ДОБАВЬТЕ ЭТОТ МЕТОД для открытия формы редактирования
        public void OpenEditForm(int productId)
        {
            var editForm = new ProductEditForm(productId);
            editForm.FormClosed += (s, args) => LoadProducts(); // Обновляем после закрытия
            editForm.ShowDialog();
        }


        private void txtSearch_TextChanged_1(object sender, EventArgs e) => LoadProducts();
        private void comboFilterSupplier_SelectedIndexChanged(object sender, EventArgs e) => LoadProducts();
        private void comboSort_SelectedIndexChanged(object sender, EventArgs e) => LoadProducts();
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            var editForm = new ProductEditForm(null);
            editForm.ShowDialog();
            LoadProducts();
        }
        private void btnOrders_Click(object sender, EventArgs e)
        {
            //var ordersForm = new OrdersForm(CurrentUserRole, currentUserId);
            //ordersForm.ShowDialog();
        }
        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            var loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }
    }
}