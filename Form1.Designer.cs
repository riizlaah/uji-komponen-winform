namespace Uji_Komponen_WinForm
{
    partial class Form1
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
            this.autocomplete1 = new System.Windows.Forms.TextBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.add = new System.Windows.Forms.Button();
            this.simpleTable1 = new Uji_Komponen_WinForm.Views.SimpleTable();
            this.del = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // autocomplete1
            // 
            this.autocomplete1.Location = new System.Drawing.Point(653, 41);
            this.autocomplete1.Name = "autocomplete1";
            this.autocomplete1.Size = new System.Drawing.Size(233, 22);
            this.autocomplete1.TabIndex = 0;
            this.autocomplete1.TextChanged += new System.EventHandler(this.onAutoCompleteChanged);
            this.autocomplete1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.onACKeyUp);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 16;
            this.listBox1.Location = new System.Drawing.Point(653, 63);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(233, 84);
            this.listBox1.TabIndex = 1;
            this.listBox1.Visible = false;
            this.listBox1.KeyUp += new System.Windows.Forms.KeyEventHandler(this.onListBoxKeyUp);
            this.listBox1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.onListBoxDoubleClick);
            // 
            // add
            // 
            this.add.Location = new System.Drawing.Point(13, 325);
            this.add.Name = "add";
            this.add.Size = new System.Drawing.Size(75, 23);
            this.add.TabIndex = 2;
            this.add.Text = "Add";
            this.add.UseVisualStyleBackColor = true;
            this.add.Click += new System.EventHandler(this.onAdd);
            // 
            // simpleTable1
            // 
            this.simpleTable1.AutoScroll = true;
            this.simpleTable1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.simpleTable1.DataSource = null;
            this.simpleTable1.Location = new System.Drawing.Point(13, 13);
            this.simpleTable1.Name = "simpleTable1";
            this.simpleTable1.Padding = new System.Windows.Forms.Padding(3);
            this.simpleTable1.Size = new System.Drawing.Size(447, 297);
            this.simpleTable1.TabIndex = 3;
            // 
            // del
            // 
            this.del.Location = new System.Drawing.Point(385, 325);
            this.del.Name = "del";
            this.del.Size = new System.Drawing.Size(75, 23);
            this.del.TabIndex = 4;
            this.del.Text = "Delete";
            this.del.UseVisualStyleBackColor = true;
            this.del.Click += new System.EventHandler(this.onDel);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1145, 607);
            this.Controls.Add(this.del);
            this.Controls.Add(this.simpleTable1);
            this.Controls.Add(this.add);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.autocomplete1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox autocomplete1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button add;
        private Views.SimpleTable simpleTable1;
        private System.Windows.Forms.Button del;
    }
}

