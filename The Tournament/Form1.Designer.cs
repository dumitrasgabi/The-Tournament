namespace The_Tournament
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            btnPlay = new Button();
            btnEdit = new Button();
            btnQuit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Reem Kufi", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(57, 39);
            label1.Name = "label1";
            label1.Size = new Size(389, 67);
            label1.TabIndex = 0;
            label1.Text = "THE TOURNAMENT";
            // 
            // btnPlay
            // 
            btnPlay.BackColor = Color.White;
            btnPlay.Font = new Font("Reem Kufi", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPlay.Location = new Point(142, 158);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(200, 50);
            btnPlay.TabIndex = 1;
            btnPlay.Text = "Simulate";
            btnPlay.UseVisualStyleBackColor = false;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.White;
            btnEdit.Font = new Font("Reem Kufi", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEdit.Location = new Point(142, 250);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(200, 50);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "Edit Teams";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnQuit
            // 
            btnQuit.BackColor = Color.White;
            btnQuit.Font = new Font("Reem Kufi", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnQuit.Location = new Point(142, 344);
            btnQuit.Name = "btnQuit";
            btnQuit.Size = new Size(200, 50);
            btnQuit.TabIndex = 3;
            btnQuit.Text = "Quit";
            btnQuit.UseVisualStyleBackColor = false;
            btnQuit.Click += btnQuit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Desktop;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(482, 453);
            Controls.Add(btnQuit);
            Controls.Add(btnEdit);
            Controls.Add(btnPlay);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "The Tournament";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnPlay;
        private Button btnEdit;
        private Button btnQuit;
    }
}
