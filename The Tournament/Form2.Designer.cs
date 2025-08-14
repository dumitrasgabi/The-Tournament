namespace The_Tournament
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            listViewTeams = new ListView();
            colID = new ColumnHeader();
            colName = new ColumnHeader();
            colCoef = new ColumnHeader();
            tbID = new TextBox();
            tbName = new TextBox();
            tbCoef = new TextBox();
            btnAdd = new Button();
            btnRemove = new Button();
            btnLoad = new Button();
            SuspendLayout();
            // 
            // listViewTeams
            // 
            listViewTeams.BackColor = Color.White;
            listViewTeams.Columns.AddRange(new ColumnHeader[] { colID, colName, colCoef });
            listViewTeams.Location = new Point(28, 40);
            listViewTeams.Name = "listViewTeams";
            listViewTeams.Size = new Size(755, 285);
            listViewTeams.TabIndex = 0;
            listViewTeams.UseCompatibleStateImageBehavior = false;
            listViewTeams.View = View.Details;
            // 
            // colID
            // 
            colID.Text = "ID";
            colID.Width = 250;
            // 
            // colName
            // 
            colName.Text = "Name";
            colName.Width = 250;
            // 
            // colCoef
            // 
            colCoef.Text = "Coeff.";
            colCoef.Width = 250;
            // 
            // tbID
            // 
            tbID.Location = new Point(28, 356);
            tbID.Name = "tbID";
            tbID.PlaceholderText = "ID";
            tbID.Size = new Size(874, 33);
            tbID.TabIndex = 1;
            // 
            // tbName
            // 
            tbName.Location = new Point(28, 413);
            tbName.Name = "tbName";
            tbName.PlaceholderText = "Name";
            tbName.Size = new Size(874, 33);
            tbName.TabIndex = 2;
            // 
            // tbCoef
            // 
            tbCoef.Location = new Point(28, 472);
            tbCoef.Name = "tbCoef";
            tbCoef.PlaceholderText = "Coefficient";
            tbCoef.Size = new Size(874, 33);
            tbCoef.TabIndex = 4;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.White;
            btnAdd.ForeColor = Color.LimeGreen;
            btnAdd.Location = new Point(812, 250);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(90, 75);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.ForeColor = Color.Firebrick;
            btnRemove.Location = new Point(812, 143);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(90, 75);
            btnRemove.TabIndex = 6;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnLoad
            // 
            btnLoad.ForeColor = Color.Navy;
            btnLoad.Location = new Point(812, 40);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(90, 75);
            btnLoad.TabIndex = 7;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(11F, 31F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(922, 525);
            Controls.Add(btnLoad);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(tbCoef);
            Controls.Add(tbName);
            Controls.Add(tbID);
            Controls.Add(listViewTeams);
            Font = new Font("Reem Kufi", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ActiveCaptionText;
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Edit List";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView listViewTeams;
        private TextBox tbID;
        private TextBox tbName;
        private TextBox tbCoef;
        private Button btnAdd;
        private Button btnRemove;
        private ColumnHeader colID;
        private ColumnHeader colName;
        private ColumnHeader colCoef;
        private Button btnLoad;
    }
}