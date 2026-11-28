namespace MiniSupermarket.WinForms;

partial class FormCustomerManagement
{
    private System.ComponentModel.IContainer? components = null;
    private DataGridView dgvCustomers = null!;
    private TextBox txtCustomerId = null!;
    private TextBox txtCustomerName = null!;
    private TextBox txtPhoneNumber = null!;
    private TextBox txtAddress = null!;
    private TextBox txtRewardPoints = null!;
    private TextBox txtKeyword = null!;
    private ComboBox cboMembershipRank = null!;
    private Button btnLoad = null!;
    private Button btnAdd = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;
    private Button btnSearch = null!;
    private TableLayoutPanel root = null!;
    private TableLayoutPanel fields = null!;
    private FlowLayoutPanel actions = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        dgvCustomers = new DataGridView();
        txtCustomerId = new TextBox();
        txtCustomerName = new TextBox();
        txtPhoneNumber = new TextBox();
        txtAddress = new TextBox();
        txtRewardPoints = new TextBox();
        txtKeyword = new TextBox();
        cboMembershipRank = new ComboBox();
        btnLoad = new Button();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnSearch = new Button();
        root = new TableLayoutPanel();
        title = new Label();
        fields = new TableLayoutPanel();
        idLabel = new Label();
        nameLabel = new Label();
        phoneLabel = new Label();
        addressLabel = new Label();
        pointsLabel = new Label();
        rankLabel = new Label();
        actions = new FlowLayoutPanel();
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
        root.SuspendLayout();
        fields.SuspendLayout();
        actions.SuspendLayout();
        SuspendLayout();
        // 
        // dgvCustomers
        // 
        dgvCustomers.AllowUserToAddRows = false;
        dgvCustomers.AllowUserToDeleteRows = false;
        dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCustomers.ColumnHeadersHeight = 29;
        dgvCustomers.Dock = DockStyle.Fill;
        dgvCustomers.Location = new Point(17, 442);
        dgvCustomers.Margin = new Padding(3, 4, 3, 4);
        dgvCustomers.MultiSelect = false;
        dgvCustomers.Name = "dgvCustomers";
        dgvCustomers.ReadOnly = true;
        dgvCustomers.RowHeadersVisible = false;
        dgvCustomers.RowHeadersWidth = 51;
        dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCustomers.Size = new Size(1223, 551);
        dgvCustomers.TabIndex = 3;
        dgvCustomers.CellClick += dgvCustomers_CellClick;
        // 
        // txtCustomerId
        // 
        txtCustomerId.Dock = DockStyle.Fill;
        txtCustomerId.Location = new Point(151, 13);
        txtCustomerId.Margin = new Padding(3, 8, 9, 8);
        txtCustomerId.Name = "txtCustomerId";
        txtCustomerId.ReadOnly = true;
        txtCustomerId.Size = new Size(356, 27);
        txtCustomerId.TabIndex = 1;
        // 
        // txtCustomerName
        // 
        txtCustomerName.Dock = DockStyle.Fill;
        txtCustomerName.Location = new Point(668, 13);
        txtCustomerName.Margin = new Padding(3, 8, 9, 8);
        txtCustomerName.Name = "txtCustomerName";
        txtCustomerName.Size = new Size(541, 27);
        txtCustomerName.TabIndex = 3;
        // 
        // txtPhoneNumber
        // 
        txtPhoneNumber.Dock = DockStyle.Fill;
        txtPhoneNumber.Location = new Point(151, 100);
        txtPhoneNumber.Margin = new Padding(3, 8, 9, 8);
        txtPhoneNumber.Name = "txtPhoneNumber";
        txtPhoneNumber.Size = new Size(356, 27);
        txtPhoneNumber.TabIndex = 5;
        // 
        // txtAddress
        // 
        txtAddress.Dock = DockStyle.Fill;
        txtAddress.Location = new Point(668, 100);
        txtAddress.Margin = new Padding(3, 8, 9, 8);
        txtAddress.Name = "txtAddress";
        txtAddress.Size = new Size(541, 27);
        txtAddress.TabIndex = 7;
        // 
        // txtRewardPoints
        // 
        txtRewardPoints.Dock = DockStyle.Fill;
        txtRewardPoints.Location = new Point(151, 187);
        txtRewardPoints.Margin = new Padding(3, 8, 9, 8);
        txtRewardPoints.Name = "txtRewardPoints";
        txtRewardPoints.Size = new Size(356, 27);
        txtRewardPoints.TabIndex = 9;
        txtRewardPoints.Text = "0";
        // 
        // txtKeyword
        // 
        txtKeyword.Location = new Point(483, 13);
        txtKeyword.Margin = new Padding(9, 4, 3, 4);
        txtKeyword.Name = "txtKeyword";
        txtKeyword.PlaceholderText = "Tên hoặc số điện thoại...";
        txtKeyword.Size = new Size(251, 27);
        txtKeyword.TabIndex = 4;
        // 
        // cboMembershipRank
        // 
        cboMembershipRank.Dock = DockStyle.Fill;
        cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMembershipRank.FormattingEnabled = true;
        cboMembershipRank.Items.AddRange(new object[] { "Chuẩn", "Bạc", "Vàng", "Bạch Kim" });
        cboMembershipRank.Location = new Point(668, 187);
        cboMembershipRank.Margin = new Padding(3, 8, 9, 8);
        cboMembershipRank.Name = "cboMembershipRank";
        cboMembershipRank.Size = new Size(541, 28);
        cboMembershipRank.TabIndex = 11;
        cboMembershipRank.SelectedIndexChanged += cboMembershipRank_SelectedIndexChanged;
        // 
        // btnLoad
        // 
        btnLoad.Location = new Point(5, 13);
        btnLoad.Margin = new Padding(3, 4, 3, 4);
        btnLoad.Name = "btnLoad";
        btnLoad.Size = new Size(128, 45);
        btnLoad.TabIndex = 0;
        btnLoad.Text = "Tải danh sách";
        btnLoad.Click += btnLoad_Click;
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(139, 13);
        btnAdd.Margin = new Padding(3, 4, 3, 4);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(103, 45);
        btnAdd.TabIndex = 1;
        btnAdd.Text = "Thêm";
        btnAdd.Click += btnAdd_Click;
        // 
        // btnUpdate
        // 
        btnUpdate.Location = new Point(248, 13);
        btnUpdate.Margin = new Padding(3, 4, 3, 4);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(114, 45);
        btnUpdate.TabIndex = 2;
        btnUpdate.Text = "Cập nhật";
        btnUpdate.Click += btnUpdate_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(368, 13);
        btnDelete.Margin = new Padding(3, 4, 3, 4);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(103, 45);
        btnDelete.TabIndex = 3;
        btnDelete.Text = "Xóa";
        btnDelete.Click += btnDelete_Click;
        // 
        // btnSearch
        // 
        btnSearch.Location = new Point(740, 13);
        btnSearch.Margin = new Padding(3, 4, 3, 4);
        btnSearch.Name = "btnSearch";
        btnSearch.Size = new Size(114, 45);
        btnSearch.TabIndex = 5;
        btnSearch.Text = "Tìm kiếm";
        btnSearch.Click += btnSearch_Click;
        // 
        // root
        // 
        root.ColumnCount = 1;
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        root.Controls.Add(title, 0, 0);
        root.Controls.Add(fields, 0, 1);
        root.Controls.Add(actions, 0, 2);
        root.Controls.Add(dgvCustomers, 0, 3);
        root.Dock = DockStyle.Fill;
        root.Location = new Point(0, 0);
        root.Margin = new Padding(3, 4, 3, 4);
        root.Name = "root";
        root.Padding = new Padding(14, 16, 14, 16);
        root.RowCount = 4;
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 73F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 280F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 69F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.Size = new Size(1257, 1013);
        root.TabIndex = 0;
        // 
        // title
        // 
        title.Dock = DockStyle.Fill;
        title.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        title.ForeColor = Color.DarkSlateBlue;
        title.Location = new Point(17, 16);
        title.Name = "title";
        title.Size = new Size(1223, 73);
        title.TabIndex = 0;
        title.Text = "QUẢN LÝ KHÁCH HÀNG";
        title.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // fields
        // 
        fields.ColumnCount = 4;
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 143F));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 149F));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        fields.Controls.Add(idLabel, 0, 0);
        fields.Controls.Add(txtCustomerId, 1, 0);
        fields.Controls.Add(nameLabel, 2, 0);
        fields.Controls.Add(txtCustomerName, 3, 0);
        fields.Controls.Add(phoneLabel, 0, 1);
        fields.Controls.Add(txtPhoneNumber, 1, 1);
        fields.Controls.Add(addressLabel, 2, 1);
        fields.Controls.Add(txtAddress, 3, 1);
        fields.Controls.Add(pointsLabel, 0, 2);
        fields.Controls.Add(txtRewardPoints, 1, 2);
        fields.Controls.Add(rankLabel, 2, 2);
        fields.Controls.Add(cboMembershipRank, 3, 2);
        fields.Dock = DockStyle.Fill;
        fields.Location = new Point(17, 93);
        fields.Margin = new Padding(3, 4, 3, 4);
        fields.Name = "fields";
        fields.Padding = new Padding(5);
        fields.RowCount = 3;
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 33.333F));
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 33.333F));
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 33.334F));
        fields.Size = new Size(1223, 272);
        fields.TabIndex = 1;
        // 
        // idLabel
        // 
        idLabel.Dock = DockStyle.Fill;
        idLabel.Location = new Point(8, 5);
        idLabel.Name = "idLabel";
        idLabel.Size = new Size(137, 87);
        idLabel.TabIndex = 0;
        idLabel.Text = "Mã khách hàng:";
        idLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // nameLabel
        // 
        nameLabel.Dock = DockStyle.Fill;
        nameLabel.Location = new Point(519, 5);
        nameLabel.Name = "nameLabel";
        nameLabel.Size = new Size(143, 87);
        nameLabel.TabIndex = 2;
        nameLabel.Text = "Họ và tên:";
        nameLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // phoneLabel
        // 
        phoneLabel.Dock = DockStyle.Fill;
        phoneLabel.Location = new Point(8, 92);
        phoneLabel.Name = "phoneLabel";
        phoneLabel.Size = new Size(137, 87);
        phoneLabel.TabIndex = 4;
        phoneLabel.Text = "Số điện thoại:";
        phoneLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // addressLabel
        // 
        addressLabel.Dock = DockStyle.Fill;
        addressLabel.Location = new Point(519, 92);
        addressLabel.Name = "addressLabel";
        addressLabel.Size = new Size(143, 87);
        addressLabel.TabIndex = 6;
        addressLabel.Text = "Địa chỉ:";
        addressLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pointsLabel
        // 
        pointsLabel.Dock = DockStyle.Fill;
        pointsLabel.Location = new Point(8, 179);
        pointsLabel.Name = "pointsLabel";
        pointsLabel.Size = new Size(137, 88);
        pointsLabel.TabIndex = 8;
        pointsLabel.Text = "Điểm thưởng:";
        pointsLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // rankLabel
        // 
        rankLabel.Dock = DockStyle.Fill;
        rankLabel.Location = new Point(519, 179);
        rankLabel.Name = "rankLabel";
        rankLabel.Size = new Size(143, 88);
        rankLabel.TabIndex = 10;
        rankLabel.Text = "Hạng thành viên:";
        rankLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // actions
        // 
        actions.Controls.Add(btnLoad);
        actions.Controls.Add(btnAdd);
        actions.Controls.Add(btnUpdate);
        actions.Controls.Add(btnDelete);
        actions.Controls.Add(txtKeyword);
        actions.Controls.Add(btnSearch);
        actions.Dock = DockStyle.Fill;
        actions.Location = new Point(17, 373);
        actions.Margin = new Padding(3, 4, 3, 4);
        actions.Name = "actions";
        actions.Padding = new Padding(2, 9, 2, 3);
        actions.Size = new Size(1223, 61);
        actions.TabIndex = 2;
        actions.WrapContents = false;
        // 
        // FormCustomerManagement
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1257, 1013);
        Controls.Add(root);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(1026, 851);
        Name = "FormCustomerManagement";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý khách hàng";
        Load += FormCustomerManagement_Load;
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
        root.ResumeLayout(false);
        fields.ResumeLayout(false);
        fields.PerformLayout();
        actions.ResumeLayout(false);
        actions.PerformLayout();
        ResumeLayout(false);
    }

    private Label title;
    private Label idLabel;
    private Label nameLabel;
    private Label phoneLabel;
    private Label addressLabel;
    private Label pointsLabel;
    private Label rankLabel;
}
