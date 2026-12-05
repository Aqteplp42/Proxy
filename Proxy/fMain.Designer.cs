namespace Proxy
{
    partial class fMain
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.panLeft = new System.Windows.Forms.Panel();
            this.gboxStats = new System.Windows.Forms.GroupBox();
            this.lbTotal = new System.Windows.Forms.Label();
            this.lbOrders = new System.Windows.Forms.Label();
            this.lbRejected = new System.Windows.Forms.Label();
            this.lbAccepted = new System.Windows.Forms.Label();
            this.lbKitchen = new System.Windows.Forms.Label();
            this.gboxOrder = new System.Windows.Forms.GroupBox();
            this.btnNewShift = new System.Windows.Forms.Button();
            this.nudQuantity = new System.Windows.Forms.NumericUpDown();
            this.lbQuantity = new System.Windows.Forms.Label();
            this.lbPrice = new System.Windows.Forms.Label();
            this.lbDish = new System.Windows.Forms.Label();
            this.cboxDish = new System.Windows.Forms.ComboBox();
            this.cboxRole = new System.Windows.Forms.ComboBox();
            this.nudTable = new System.Windows.Forms.NumericUpDown();
            this.btnAccept = new System.Windows.Forms.Button();
            this.lbTable = new System.Windows.Forms.Label();
            this.Роль = new System.Windows.Forms.Label();
            this.lbTitle = new System.Windows.Forms.Label();
            this.tboxLog = new System.Windows.Forms.TextBox();
            this.panLeft.SuspendLayout();
            this.gboxStats.SuspendLayout();
            this.gboxOrder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTable)).BeginInit();
            this.SuspendLayout();
            // 
            // panLeft
            // 
            this.panLeft.Controls.Add(this.gboxStats);
            this.panLeft.Controls.Add(this.gboxOrder);
            this.panLeft.Location = new System.Drawing.Point(0, 41);
            this.panLeft.Name = "panLeft";
            this.panLeft.Size = new System.Drawing.Size(302, 467);
            this.panLeft.TabIndex = 7;
            // 
            // gboxStats
            // 
            this.gboxStats.Controls.Add(this.lbTotal);
            this.gboxStats.Controls.Add(this.lbOrders);
            this.gboxStats.Controls.Add(this.lbRejected);
            this.gboxStats.Controls.Add(this.lbAccepted);
            this.gboxStats.Controls.Add(this.lbKitchen);
            this.gboxStats.Location = new System.Drawing.Point(3, 301);
            this.gboxStats.Name = "gboxStats";
            this.gboxStats.Size = new System.Drawing.Size(296, 147);
            this.gboxStats.TabIndex = 1;
            this.gboxStats.TabStop = false;
            this.gboxStats.Text = "Декоратори";
            // 
            // lbTotal
            // 
            this.lbTotal.AutoSize = true;
            this.lbTotal.Location = new System.Drawing.Point(13, 131);
            this.lbTotal.Name = "lbTotal";
            this.lbTotal.Size = new System.Drawing.Size(36, 13);
            this.lbTotal.TabIndex = 24;
            this.lbTotal.Text = "Сума:";
            // 
            // lbOrders
            // 
            this.lbOrders.AutoSize = true;
            this.lbOrders.Location = new System.Drawing.Point(13, 98);
            this.lbOrders.Name = "lbOrders";
            this.lbOrders.Size = new System.Drawing.Size(109, 13);
            this.lbOrders.TabIndex = 23;
            this.lbOrders.Text = "Замовлень на кухні:";
            // 
            // lbRejected
            // 
            this.lbRejected.AutoSize = true;
            this.lbRejected.Location = new System.Drawing.Point(13, 74);
            this.lbRejected.Name = "lbRejected";
            this.lbRejected.Size = new System.Drawing.Size(60, 13);
            this.lbRejected.TabIndex = 22;
            this.lbRejected.Text = "Відхилено:";
            // 
            // lbAccepted
            // 
            this.lbAccepted.AutoSize = true;
            this.lbAccepted.Location = new System.Drawing.Point(15, 50);
            this.lbAccepted.Name = "lbAccepted";
            this.lbAccepted.Size = new System.Drawing.Size(59, 13);
            this.lbAccepted.TabIndex = 21;
            this.lbAccepted.Text = "Прийнято:";
            // 
            // lbKitchen
            // 
            this.lbKitchen.AutoSize = true;
            this.lbKitchen.Location = new System.Drawing.Point(13, 27);
            this.lbKitchen.Name = "lbKitchen";
            this.lbKitchen.Size = new System.Drawing.Size(39, 13);
            this.lbKitchen.TabIndex = 20;
            this.lbKitchen.Text = "Кухня:";
            // 
            // gboxOrder
            // 
            this.gboxOrder.Controls.Add(this.btnNewShift);
            this.gboxOrder.Controls.Add(this.nudQuantity);
            this.gboxOrder.Controls.Add(this.lbQuantity);
            this.gboxOrder.Controls.Add(this.lbPrice);
            this.gboxOrder.Controls.Add(this.lbDish);
            this.gboxOrder.Controls.Add(this.cboxDish);
            this.gboxOrder.Controls.Add(this.cboxRole);
            this.gboxOrder.Controls.Add(this.nudTable);
            this.gboxOrder.Controls.Add(this.btnAccept);
            this.gboxOrder.Controls.Add(this.lbTable);
            this.gboxOrder.Controls.Add(this.Роль);
            this.gboxOrder.Location = new System.Drawing.Point(3, 3);
            this.gboxOrder.Name = "gboxOrder";
            this.gboxOrder.Size = new System.Drawing.Size(296, 224);
            this.gboxOrder.TabIndex = 0;
            this.gboxOrder.TabStop = false;
            this.gboxOrder.Text = "Трикутник";
            // 
            // btnNewShift
            // 
            this.btnNewShift.Location = new System.Drawing.Point(215, 195);
            this.btnNewShift.Name = "btnNewShift";
            this.btnNewShift.Size = new System.Drawing.Size(75, 23);
            this.btnNewShift.TabIndex = 21;
            this.btnNewShift.Text = "Нова зміна";
            this.btnNewShift.UseVisualStyleBackColor = true;
            this.btnNewShift.Click += new System.EventHandler(this.btnNewShift_Click);
            // 
            // nudQuantity
            // 
            this.nudQuantity.Location = new System.Drawing.Point(171, 147);
            this.nudQuantity.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudQuantity.Name = "nudQuantity";
            this.nudQuantity.Size = new System.Drawing.Size(119, 20);
            this.nudQuantity.TabIndex = 20;
            this.nudQuantity.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // lbQuantity
            // 
            this.lbQuantity.AutoSize = true;
            this.lbQuantity.Location = new System.Drawing.Point(13, 154);
            this.lbQuantity.Name = "lbQuantity";
            this.lbQuantity.Size = new System.Drawing.Size(53, 13);
            this.lbQuantity.TabIndex = 19;
            this.lbQuantity.Text = "Кількість";
            // 
            // lbPrice
            // 
            this.lbPrice.AutoSize = true;
            this.lbPrice.Location = new System.Drawing.Point(168, 131);
            this.lbPrice.Name = "lbPrice";
            this.lbPrice.Size = new System.Drawing.Size(32, 13);
            this.lbPrice.TabIndex = 18;
            this.lbPrice.Text = "Ціна:";
            // 
            // lbDish
            // 
            this.lbDish.AutoSize = true;
            this.lbDish.Location = new System.Drawing.Point(13, 106);
            this.lbDish.Name = "lbDish";
            this.lbDish.Size = new System.Drawing.Size(43, 13);
            this.lbDish.TabIndex = 17;
            this.lbDish.Text = "Страва";
            // 
            // cboxDish
            // 
            this.cboxDish.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboxDish.FormattingEnabled = true;
            this.cboxDish.Location = new System.Drawing.Point(171, 98);
            this.cboxDish.Name = "cboxDish";
            this.cboxDish.Size = new System.Drawing.Size(121, 21);
            this.cboxDish.TabIndex = 16;
            this.cboxDish.SelectedIndexChanged += new System.EventHandler(this.cboxDish_SelectedIndexChanged);
            // 
            // cboxRole
            // 
            this.cboxRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboxRole.FormattingEnabled = true;
            this.cboxRole.Location = new System.Drawing.Point(171, 26);
            this.cboxRole.Name = "cboxRole";
            this.cboxRole.Size = new System.Drawing.Size(121, 21);
            this.cboxRole.TabIndex = 15;
            // 
            // nudTable
            // 
            this.nudTable.Location = new System.Drawing.Point(171, 61);
            this.nudTable.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nudTable.Name = "nudTable";
            this.nudTable.Size = new System.Drawing.Size(119, 20);
            this.nudTable.TabIndex = 14;
            this.nudTable.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnAccept
            // 
            this.btnAccept.Location = new System.Drawing.Point(9, 195);
            this.btnAccept.Name = "btnAccept";
            this.btnAccept.Size = new System.Drawing.Size(75, 23);
            this.btnAccept.TabIndex = 6;
            this.btnAccept.Text = "Прийняти замовлення";
            this.btnAccept.UseVisualStyleBackColor = true;
            this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);
            // 
            // lbTable
            // 
            this.lbTable.AutoSize = true;
            this.lbTable.Location = new System.Drawing.Point(13, 68);
            this.lbTable.Name = "lbTable";
            this.lbTable.Size = new System.Drawing.Size(41, 13);
            this.lbTable.TabIndex = 2;
            this.lbTable.Text = "Стіл №";
            // 
            // Роль
            // 
            this.Роль.AutoSize = true;
            this.Роль.Location = new System.Drawing.Point(9, 34);
            this.Роль.Name = "Роль";
            this.Роль.Size = new System.Drawing.Size(45, 13);
            this.Роль.TabIndex = 1;
            this.Роль.Text = "Основа";
            // 
            // lbTitle
            // 
            this.lbTitle.AutoSize = true;
            this.lbTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTitle.Location = new System.Drawing.Point(12, 9);
            this.lbTitle.Name = "lbTitle";
            this.lbTitle.Size = new System.Drawing.Size(200, 16);
            this.lbTitle.TabIndex = 0;
            this.lbTitle.Text = "Ресторан: прийом замовлень";
            // 
            // tboxLog
            // 
            this.tboxLog.Location = new System.Drawing.Point(308, 41);
            this.tboxLog.Multiline = true;
            this.tboxLog.Name = "tboxLog";
            this.tboxLog.ReadOnly = true;
            this.tboxLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tboxLog.Size = new System.Drawing.Size(564, 448);
            this.tboxLog.TabIndex = 8;
            // 
            // fMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 501);
            this.Controls.Add(this.tboxLog);
            this.Controls.Add(this.lbTitle);
            this.Controls.Add(this.panLeft);
            this.Name = "fMain";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.fMain_Load);
            this.panLeft.ResumeLayout(false);
            this.gboxStats.ResumeLayout(false);
            this.gboxStats.PerformLayout();
            this.gboxOrder.ResumeLayout(false);
            this.gboxOrder.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTable)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panLeft;
        private System.Windows.Forms.GroupBox gboxStats;
        private System.Windows.Forms.GroupBox gboxOrder;
        private System.Windows.Forms.ComboBox cboxDish;
        private System.Windows.Forms.ComboBox cboxRole;
        private System.Windows.Forms.NumericUpDown nudTable;
        private System.Windows.Forms.Button btnAccept;
        private System.Windows.Forms.Label lbTable;
        private System.Windows.Forms.Label Роль;
        private System.Windows.Forms.Label lbTitle;
        private System.Windows.Forms.Label lbDish;
        private System.Windows.Forms.Button btnNewShift;
        private System.Windows.Forms.NumericUpDown nudQuantity;
        private System.Windows.Forms.Label lbQuantity;
        private System.Windows.Forms.Label lbPrice;
        private System.Windows.Forms.Label lbTotal;
        private System.Windows.Forms.Label lbOrders;
        private System.Windows.Forms.Label lbRejected;
        private System.Windows.Forms.Label lbAccepted;
        private System.Windows.Forms.Label lbKitchen;
        private System.Windows.Forms.TextBox tboxLog;
    }
}

