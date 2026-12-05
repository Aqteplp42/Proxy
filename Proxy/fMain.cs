using System;
using System.Windows.Forms;

namespace Proxy
{
    public partial class fMain : Form
    {
        private OrderProxy _proxy;
        private IOrderService _service;

        public fMain()
        {
            InitializeComponent();

            Load += fMain_Load;
            cboxDish.SelectedIndexChanged += cboxDish_SelectedIndexChanged;
            btnAccept.Click += btnAccept_Click;
            btnNewShift.Click += btnNewShift_Click;
        }

        private void fMain_Load(object sender, EventArgs e)
        {
            cboxRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboxDish.DropDownStyle = ComboBoxStyle.DropDownList;

            cboxRole.Items.Add("Офіціант");
            cboxRole.Items.Add("Відвідувач");
            cboxRole.SelectedIndex = 0;

            foreach (string dish in RestaurantMenu.Items.Keys)
                cboxDish.Items.Add(dish);
            cboxDish.SelectedIndex = 0;

            CreateService();
            UpdateStats();
        }

        private void CreateService()
        {
            _proxy = new OrderProxy();
            _service = _proxy;
        }

        private void cboxDish_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboxDish.SelectedItem == null) return;
            decimal price = RestaurantMenu.Items[cboxDish.SelectedItem.ToString()];
            lbPrice.Text = string.Format("Ціна: {0:N2} грн", price);
        }

        private void UpdateStats()
        {
            lbKitchen.Text = _proxy.IsKitchenCreated ? "Кухня: запущена" : "Кухня: не запущена";
            lbAccepted.Text = "Прийнято: " + _proxy.AcceptedCount;
            lbRejected.Text = "Відхилено: " + _proxy.RejectedCount;
            lbOrders.Text = "Замовлень на кухні: " + _service.GetOrdersCount();
            lbTotal.Text = string.Format("Сума: {0:N2} грн", _service.GetTotal());
        }

        private void AppendLog(string text)
        {
            tboxLog.AppendText(text + Environment.NewLine);
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            _proxy.Role = cboxRole.SelectedIndex == 0 ? UserRole.Waiter : UserRole.Guest;

            string dish = cboxDish.SelectedItem.ToString();
            var order = new Order
            {
                Table = (int)nudTable.Value,
                Dish = dish,
                Quantity = (int)nudQuantity.Value,
                UnitPrice = RestaurantMenu.Items[dish]
            };

            bool wasCreated = _proxy.IsKitchenCreated;

            Cursor = Cursors.WaitCursor;
            string result = _service.AcceptOrder(order);
            Cursor = Cursors.Default;

            if (!wasCreated && _proxy.IsKitchenCreated)
                AppendLog("-- Кухню створено --");

            AppendLog(result);
            UpdateStats();
        }

        private void btnNewShift_Click(object sender, EventArgs e)
        {
            CreateService();
            tboxLog.Clear();
            UpdateStats();
        }
    }
}
