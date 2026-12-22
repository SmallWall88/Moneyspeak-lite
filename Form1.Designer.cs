namespace MoneySpeakLite
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabMain = new TabControl();
            tabSearch = new TabPage();
            btnSaveNotes = new Button();
            groupBox2 = new GroupBox();
            rtbNotes = new RichTextBox();
            groupBox1 = new GroupBox();
            rtbDetails = new RichTextBox();
            btnRemoveFavorite = new Button();
            btnAddFavorite = new Button();
            dgvTerms = new DataGridView();
            chkSearchFavoritesOnly = new CheckBox();
            cboCategory = new ComboBox();
            label2 = new Label();
            txtSearch = new TextBox();
            label1 = new Label();
            tabGlossary = new TabPage();
            tabFavorites = new TabPage();
            tabReport = new TabPage();
            btnExportGlossary = new Button();
            dgvGlossary = new DataGridView();
            dgvFavorites = new DataGridView();
            tabMain.SuspendLayout();
            tabSearch.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTerms).BeginInit();
            tabGlossary.SuspendLayout();
            tabFavorites.SuspendLayout();
            tabReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGlossary).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvFavorites).BeginInit();
            SuspendLayout();
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabSearch);
            tabMain.Controls.Add(tabGlossary);
            tabMain.Controls.Add(tabFavorites);
            tabMain.Controls.Add(tabReport);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(982, 553);
            tabMain.TabIndex = 0;
            // 
            // tabSearch
            // 
            tabSearch.Controls.Add(btnSaveNotes);
            tabSearch.Controls.Add(groupBox2);
            tabSearch.Controls.Add(groupBox1);
            tabSearch.Controls.Add(btnRemoveFavorite);
            tabSearch.Controls.Add(btnAddFavorite);
            tabSearch.Controls.Add(dgvTerms);
            tabSearch.Controls.Add(chkSearchFavoritesOnly);
            tabSearch.Controls.Add(cboCategory);
            tabSearch.Controls.Add(label2);
            tabSearch.Controls.Add(txtSearch);
            tabSearch.Controls.Add(label1);
            tabSearch.Location = new Point(4, 29);
            tabSearch.Name = "tabSearch";
            tabSearch.Padding = new Padding(3);
            tabSearch.Size = new Size(974, 520);
            tabSearch.TabIndex = 0;
            tabSearch.Text = "Search";
            tabSearch.UseVisualStyleBackColor = true;
            // 
            // btnSaveNotes
            // 
            btnSaveNotes.Location = new Point(856, 329);
            btnSaveNotes.Name = "btnSaveNotes";
            btnSaveNotes.Size = new Size(94, 29);
            btnSaveNotes.TabIndex = 10;
            btnSaveNotes.Text = "Save Notes";
            btnSaveNotes.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(rtbNotes);
            groupBox2.Location = new Point(566, 201);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(384, 125);
            groupBox2.TabIndex = 9;
            groupBox2.TabStop = false;
            groupBox2.Text = "My Notes";
            // 
            // rtbNotes
            // 
            rtbNotes.Dock = DockStyle.Fill;
            rtbNotes.Location = new Point(3, 23);
            rtbNotes.Name = "rtbNotes";
            rtbNotes.Size = new Size(378, 99);
            rtbNotes.TabIndex = 0;
            rtbNotes.Text = "";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rtbDetails);
            groupBox1.Location = new Point(563, 49);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(390, 146);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Details";
            // 
            // rtbDetails
            // 
            rtbDetails.Dock = DockStyle.Fill;
            rtbDetails.Location = new Point(3, 23);
            rtbDetails.Name = "rtbDetails";
            rtbDetails.Size = new Size(384, 120);
            rtbDetails.TabIndex = 0;
            rtbDetails.Text = "";
            // 
            // btnRemoveFavorite
            // 
            btnRemoveFavorite.Location = new Point(374, 310);
            btnRemoveFavorite.Name = "btnRemoveFavorite";
            btnRemoveFavorite.Size = new Size(127, 29);
            btnRemoveFavorite.TabIndex = 7;
            btnRemoveFavorite.Text = "Remove Favorite";
            btnRemoveFavorite.UseVisualStyleBackColor = true;
            // 
            // btnAddFavorite
            // 
            btnAddFavorite.Location = new Point(24, 310);
            btnAddFavorite.Name = "btnAddFavorite";
            btnAddFavorite.Size = new Size(138, 29);
            btnAddFavorite.TabIndex = 6;
            btnAddFavorite.Text = "Add to Favorites";
            btnAddFavorite.UseVisualStyleBackColor = true;
            // 
            // dgvTerms
            // 
            dgvTerms.AllowUserToAddRows = false;
            dgvTerms.AllowUserToDeleteRows = false;
            dgvTerms.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTerms.Location = new Point(11, 72);
            dgvTerms.Name = "dgvTerms";
            dgvTerms.ReadOnly = true;
            dgvTerms.RowHeadersWidth = 51;
            dgvTerms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTerms.Size = new Size(509, 224);
            dgvTerms.TabIndex = 5;
            // 
            // chkSearchFavoritesOnly
            // 
            chkSearchFavoritesOnly.AutoSize = true;
            chkSearchFavoritesOnly.Location = new Point(699, 5);
            chkSearchFavoritesOnly.Name = "chkSearchFavoritesOnly";
            chkSearchFavoritesOnly.Size = new Size(121, 24);
            chkSearchFavoritesOnly.TabIndex = 4;
            chkSearchFavoritesOnly.Text = "Favorites only";
            chkSearchFavoritesOnly.UseVisualStyleBackColor = true;
            // 
            // cboCategory
            // 
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.FormattingEnabled = true;
            cboCategory.Location = new Point(427, 3);
            cboCategory.Name = "cboCategory";
            cboCategory.Size = new Size(227, 28);
            cboCategory.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(340, 7);
            label2.Name = "label2";
            label2.Size = new Size(72, 20);
            label2.TabIndex = 2;
            label2.Text = "Category:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(80, 5);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(220, 27);
            txtSearch.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(9, 9);
            label1.Name = "label1";
            label1.Size = new Size(56, 20);
            label1.TabIndex = 0;
            label1.Text = "Search:";
            // 
            // tabGlossary
            // 
            tabGlossary.Controls.Add(dgvGlossary);
            tabGlossary.Location = new Point(4, 29);
            tabGlossary.Name = "tabGlossary";
            tabGlossary.Padding = new Padding(3);
            tabGlossary.Size = new Size(974, 520);
            tabGlossary.TabIndex = 1;
            tabGlossary.Text = "Glossary";
            tabGlossary.UseVisualStyleBackColor = true;
            // 
            // tabFavorites
            // 
            tabFavorites.Controls.Add(dgvFavorites);
            tabFavorites.Location = new Point(4, 29);
            tabFavorites.Name = "tabFavorites";
            tabFavorites.Padding = new Padding(3);
            tabFavorites.Size = new Size(974, 520);
            tabFavorites.TabIndex = 2;
            tabFavorites.Text = "Favorites";
            tabFavorites.UseVisualStyleBackColor = true;
            // 
            // tabReport
            // 
            tabReport.Controls.Add(btnExportGlossary);
            tabReport.Location = new Point(4, 29);
            tabReport.Name = "tabReport";
            tabReport.Padding = new Padding(3);
            tabReport.Size = new Size(974, 520);
            tabReport.TabIndex = 3;
            tabReport.Text = "Report";
            tabReport.UseVisualStyleBackColor = true;
            // 
            // btnExportGlossary
            // 
            btnExportGlossary.Location = new Point(131, 6);
            btnExportGlossary.Name = "btnExportGlossary";
            btnExportGlossary.Size = new Size(670, 78);
            btnExportGlossary.TabIndex = 0;
            btnExportGlossary.Text = "Export My Glossary";
            btnExportGlossary.UseVisualStyleBackColor = true;
            // 
            // dgvGlossary
            // 
            dgvGlossary.AllowUserToAddRows = false;
            dgvGlossary.AllowUserToDeleteRows = false;
            dgvGlossary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvGlossary.Dock = DockStyle.Fill;
            dgvGlossary.Location = new Point(3, 3);
            dgvGlossary.Name = "dgvGlossary";
            dgvGlossary.ReadOnly = true;
            dgvGlossary.RowHeadersWidth = 51;
            dgvGlossary.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGlossary.Size = new Size(968, 514);
            dgvGlossary.TabIndex = 0;
            // 
            // dgvFavorites
            // 
            dgvFavorites.AllowUserToAddRows = false;
            dgvFavorites.AllowUserToDeleteRows = false;
            dgvFavorites.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFavorites.Dock = DockStyle.Fill;
            dgvFavorites.Location = new Point(3, 3);
            dgvFavorites.Name = "dgvFavorites";
            dgvFavorites.ReadOnly = true;
            dgvFavorites.RowHeadersWidth = 51;
            dgvFavorites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFavorites.Size = new Size(968, 514);
            dgvFavorites.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 553);
            Controls.Add(tabMain);
            Name = "Form1";
            Text = "MoneySpeak Lite";
            tabMain.ResumeLayout(false);
            tabSearch.ResumeLayout(false);
            tabSearch.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTerms).EndInit();
            tabGlossary.ResumeLayout(false);
            tabFavorites.ResumeLayout(false);
            tabReport.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvGlossary).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvFavorites).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabSearch;
        private TabPage tabGlossary;
        private TabPage tabFavorites;
        private TabPage tabReport;
        private TextBox txtSearch;
        private Label label1;
        private Label label2;
        private CheckBox chkSearchFavoritesOnly;
        private ComboBox cboCategory;
        private DataGridView dgvTerms;
        private Button btnRemoveFavorite;
        private Button btnAddFavorite;
        private GroupBox groupBox1;
        private RichTextBox rtbDetails;
        private Button btnSaveNotes;
        private GroupBox groupBox2;
        private RichTextBox rtbNotes;
        private Button btnExportGlossary;
        private DataGridView dgvGlossary;
        private DataGridView dgvFavorites;
    }
}
