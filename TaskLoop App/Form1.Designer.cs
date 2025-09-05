namespace TaskLoop_App
{
    partial class Todolist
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
            this.TododataGridView = new System.Windows.Forms.DataGridView();
            this.savebutton = new System.Windows.Forms.Button();
            this.editbutton = new System.Windows.Forms.Button();
            this.deletebutton = new System.Windows.Forms.Button();
            this.newtaskbutton = new System.Windows.Forms.Button();
            this.textBoxdescription = new System.Windows.Forms.TextBox();
            this.textboxtitle = new System.Windows.Forms.TextBox();
            this.taskloop = new System.Windows.Forms.Label();
            this.titlelabel = new System.Windows.Forms.Label();
            this.descriptionlabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.TododataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // TododataGridView
            // 
            this.TododataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.TododataGridView.Location = new System.Drawing.Point(304, 297);
            this.TododataGridView.Name = "TododataGridView";
            this.TododataGridView.RowHeadersWidth = 51;
            this.TododataGridView.RowTemplate.Height = 24;
            this.TododataGridView.Size = new System.Drawing.Size(1065, 348);
            this.TododataGridView.TabIndex = 18;
            // 
            // savebutton
            // 
            this.savebutton.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.savebutton.Location = new System.Drawing.Point(1112, 241);
            this.savebutton.Name = "savebutton";
            this.savebutton.Size = new System.Drawing.Size(244, 38);
            this.savebutton.TabIndex = 17;
            this.savebutton.Text = "Save";
            this.savebutton.UseVisualStyleBackColor = true;
            // 
            // editbutton
            // 
            this.editbutton.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.editbutton.Location = new System.Drawing.Point(842, 241);
            this.editbutton.Name = "editbutton";
            this.editbutton.Size = new System.Drawing.Size(252, 38);
            this.editbutton.TabIndex = 16;
            this.editbutton.Text = "Edit";
            this.editbutton.UseVisualStyleBackColor = true;
            // 
            // deletebutton
            // 
            this.deletebutton.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deletebutton.Location = new System.Drawing.Point(578, 241);
            this.deletebutton.Name = "deletebutton";
            this.deletebutton.Size = new System.Drawing.Size(248, 38);
            this.deletebutton.TabIndex = 15;
            this.deletebutton.Text = "Delete Task";
            this.deletebutton.UseVisualStyleBackColor = true;
            // 
            // newtaskbutton
            // 
            this.newtaskbutton.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.newtaskbutton.Location = new System.Drawing.Point(304, 241);
            this.newtaskbutton.Name = "newtaskbutton";
            this.newtaskbutton.Size = new System.Drawing.Size(259, 38);
            this.newtaskbutton.TabIndex = 14;
            this.newtaskbutton.Text = "Add New Task";
            this.newtaskbutton.UseVisualStyleBackColor = true;
            // 
            // textBoxdescription
            // 
            this.textBoxdescription.BackColor = System.Drawing.Color.Silver;
            this.textBoxdescription.Location = new System.Drawing.Point(304, 196);
            this.textBoxdescription.Name = "textBoxdescription";
            this.textBoxdescription.Size = new System.Drawing.Size(1052, 22);
            this.textBoxdescription.TabIndex = 13;
            // 
            // textboxtitle
            // 
            this.textboxtitle.BackColor = System.Drawing.Color.Silver;
            this.textboxtitle.Location = new System.Drawing.Point(304, 119);
            this.textboxtitle.Name = "textboxtitle";
            this.textboxtitle.Size = new System.Drawing.Size(1052, 22);
            this.textboxtitle.TabIndex = 12;
            // 
            // taskloop
            // 
            this.taskloop.BackColor = System.Drawing.Color.DarkMagenta;
            this.taskloop.Font = new System.Drawing.Font("Forte", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.taskloop.Location = new System.Drawing.Point(271, 2);
            this.taskloop.Name = "taskloop";
            this.taskloop.Size = new System.Drawing.Size(1098, 114);
            this.taskloop.TabIndex = 11;
            this.taskloop.Text = "Task Loop";
            this.taskloop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // titlelabel
            // 
            this.titlelabel.AutoSize = true;
            this.titlelabel.Font = new System.Drawing.Font("Bahnschrift", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titlelabel.ForeColor = System.Drawing.Color.White;
            this.titlelabel.Location = new System.Drawing.Point(300, 95);
            this.titlelabel.Name = "titlelabel";
            this.titlelabel.Size = new System.Drawing.Size(42, 21);
            this.titlelabel.TabIndex = 19;
            this.titlelabel.Text = "Title";
            // 
            // descriptionlabel
            // 
            this.descriptionlabel.AutoSize = true;
            this.descriptionlabel.Font = new System.Drawing.Font("Bahnschrift", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.descriptionlabel.ForeColor = System.Drawing.Color.White;
            this.descriptionlabel.Location = new System.Drawing.Point(300, 172);
            this.descriptionlabel.Name = "descriptionlabel";
            this.descriptionlabel.Size = new System.Drawing.Size(95, 21);
            this.descriptionlabel.TabIndex = 20;
            this.descriptionlabel.Text = "Description";
            // 
            // Todolist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkMagenta;
            this.ClientSize = new System.Drawing.Size(1826, 696);
            this.Controls.Add(this.descriptionlabel);
            this.Controls.Add(this.titlelabel);
            this.Controls.Add(this.TododataGridView);
            this.Controls.Add(this.savebutton);
            this.Controls.Add(this.editbutton);
            this.Controls.Add(this.deletebutton);
            this.Controls.Add(this.newtaskbutton);
            this.Controls.Add(this.textBoxdescription);
            this.Controls.Add(this.textboxtitle);
            this.Controls.Add(this.taskloop);
            this.Name = "Todolist";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Todolist_Load);
            ((System.ComponentModel.ISupportInitialize)(this.TododataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView TododataGridView;
        private System.Windows.Forms.Button savebutton;
        private System.Windows.Forms.Button editbutton;
        private System.Windows.Forms.Button deletebutton;
        private System.Windows.Forms.Button newtaskbutton;
        private System.Windows.Forms.TextBox textBoxdescription;
        private System.Windows.Forms.TextBox textboxtitle;
        private System.Windows.Forms.Label taskloop;
        private System.Windows.Forms.Label titlelabel;
        private System.Windows.Forms.Label descriptionlabel;
    }
}