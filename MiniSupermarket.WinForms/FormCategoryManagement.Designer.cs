namespace MiniSupermarket.WinForms;

partial class FormCategoryManagement
{
    private System.ComponentModel.IContainer? components = null;
    private DataGridView dgvCategories = null!;
    private TextBox txtId = null!;
    private TextBox txtCategoryName = null!;
    private TextBox txtDescription = null!;
    private TextBox txtKeyword = null!;
    private Button btnLoad = null!;
    private Button btnAdd = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;
    private Button btnSearch = null!;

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
        dgvCategories = new DataGridView();
        txtId = new TextBox();
        txtCategoryName = new TextBox();
        txtDescription = new TextBox();
        txtKeyword = new TextBox();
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
        descriptionLabel = new Label();
        actions = new FlowLayoutPanel();
        ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
        root.SuspendLayout();
        fields.SuspendLayout();
        actions.SuspendLayout();
        SuspendLayout();
        // 
        // dgvCategories
        // 
        dgvCategories.AllowUserToAddRows = false;
        dgvCategories.AllowUserToDeleteRows = false;
        dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCategories.ColumnHeadersHeight = 29;
        dgvCategories.Dock = DockStyle.Fill;
        dgvCategories.Location = new Point(17, 322);
        dgvCategories.Margin = new Padding(3, 4, 3, 4);
        dgvCategories.MultiSelect = false;
        dgvCategories.Name = "dgvCategories";
        dgvCategories.ReadOnly = true;
        dgvCategories.RowHeadersVisible = false;
        dgvCategories.RowHeadersWidth = 51;
        dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvCategories.Size = new Size(1109, 525);
        dgvCategories.TabIndex = 3;
        dgvCategories.CellClick += dgvCategories_CellClick;
        // 
        // txtId
        // 
        txtId.Dock = DockStyle.Fill;
        txtId.Location = new Point(134, 13);
        txtId.Margin = new Padding(3, 8, 9, 8);
        txtId.Name = "txtId";
        txtId.ReadOnly = true;
        txtId.Size = new Size(322, 27);
        txtId.TabIndex = 1;
        // 
        // txtCategoryName
        // 
        txtCategoryName.Dock = DockStyle.Fill;
        txtCategoryName.Location = new Point(605, 13);
        txtCategoryName.Margin = new Padding(3, 8, 9, 8);
        txtCategoryName.Name = "txtCategoryName";
        txtCategoryName.Size = new Size(490, 27);
        txtCategoryName.TabIndex = 3;
        // 
        // txtDescription
        // 
        fields.SetColumnSpan(txtDescription, 3);
        txtDescription.Dock = DockStyle.Fill;
        txtDescription.Location = new Point(134, 84);
        txtDescription.Margin = new Padding(3, 8, 9, 8);
        txtDescription.Name = "txtDescription";
        txtDescription.Size = new Size(961, 27);
        txtDescription.TabIndex = 5;
        // 
        // txtKeyword
        // 
        txtKeyword.Location = new Point(483, 13);
        txtKeyword.Margin = new Padding(9, 4, 3, 4);
        txtKeyword.Name = "txtKeyword";
        txtKeyword.PlaceholderText = "Nhập từ khóa tìm kiếm...";
        txtKeyword.Size = new Size(251, 27);
        txtKeyword.TabIndex = 4;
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
        root.Controls.Add(dgvCategories, 0, 3);
        root.Dock = DockStyle.Fill;
        root.Location = new Point(0, 0);
        root.Margin = new Padding(3, 4, 3, 4);
        root.Name = "root";
        root.Padding = new Padding(14, 16, 14, 16);
        root.RowCount = 4;
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 73F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 160F));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 69F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        root.Size = new Size(1143, 867);
        root.TabIndex = 0;
        // 
        // title
        // 
        title.Dock = DockStyle.Fill;
        title.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        title.ForeColor = Color.DarkSlateBlue;
        title.Location = new Point(17, 16);
        title.Name = "title";
        title.Size = new Size(1109, 73);
        title.TabIndex = 0;
        title.Text = "QUẢN LÝ NHÓM HÀNG";
        title.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // fields
        // 
        fields.ColumnCount = 4;
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 126F));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 137F));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        fields.Controls.Add(idLabel, 0, 0);
        fields.Controls.Add(txtId, 1, 0);
        fields.Controls.Add(nameLabel, 2, 0);
        fields.Controls.Add(txtCategoryName, 3, 0);
        fields.Controls.Add(descriptionLabel, 0, 1);
        fields.Controls.Add(txtDescription, 1, 1);
        fields.Dock = DockStyle.Fill;
        fields.Location = new Point(17, 93);
        fields.Margin = new Padding(3, 4, 3, 4);
        fields.Name = "fields";
        fields.Padding = new Padding(5);
        fields.RowCount = 2;
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        fields.Size = new Size(1109, 152);
        fields.TabIndex = 1;
        // 
        // idLabel
        // 
        idLabel.Dock = DockStyle.Fill;
        idLabel.Location = new Point(8, 5);
        idLabel.Name = "idLabel";
        idLabel.Size = new Size(120, 71);
        idLabel.TabIndex = 0;
        idLabel.Text = "Mã nhóm hàng:";
        idLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // nameLabel
        // 
        nameLabel.Dock = DockStyle.Fill;
        nameLabel.Location = new Point(468, 5);
        nameLabel.Name = "nameLabel";
        nameLabel.Size = new Size(131, 71);
        nameLabel.TabIndex = 2;
        nameLabel.Text = "Tên nhóm hàng:";
        nameLabel.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // descriptionLabel
        // 
        descriptionLabel.Dock = DockStyle.Fill;
        descriptionLabel.Location = new Point(8, 76);
        descriptionLabel.Name = "descriptionLabel";
        descriptionLabel.Size = new Size(120, 71);
        descriptionLabel.TabIndex = 4;
        descriptionLabel.Text = "Mô tả:";
        descriptionLabel.TextAlign = ContentAlignment.MiddleLeft;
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
        actions.Location = new Point(17, 253);
        actions.Margin = new Padding(3, 4, 3, 4);
        actions.Name = "actions";
        actions.Padding = new Padding(2, 9, 2, 3);
        actions.Size = new Size(1109, 61);
        actions.TabIndex = 2;
        actions.WrapContents = false;
        // 
        // FormCategoryManagement
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1143, 867);
        Controls.Add(root);
        Margin = new Padding(3, 4, 3, 4);
        MinimumSize = new Size(912, 678);
        Name = "FormCategoryManagement";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Quản lý nhóm hàng";
        Load += FormCategoryManagement_Load;
        ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
        root.ResumeLayout(false);
        fields.ResumeLayout(false);
        fields.PerformLayout();
        actions.ResumeLayout(false);
        actions.PerformLayout();
        ResumeLayout(false);
    }

    private TableLayoutPanel fields;
    private Label idLabel;
    private Label nameLabel;
    private Label descriptionLabel;
    private TableLayoutPanel root;
    private Label title;
    private FlowLayoutPanel actions;
}
