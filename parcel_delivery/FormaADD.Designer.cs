namespace parcel_delivery
{
    partial class FormaADD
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
            this.components = new System.ComponentModel.Container();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.parcel_deliveryDataSet = new parcel_delivery.parcel_deliveryDataSet();
            this.parcelsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.parcelsTableAdapter = new parcel_delivery.parcel_deliveryDataSetTableAdapters.parcelsTableAdapter();
            this.sendersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.sendersTableAdapter = new parcel_delivery.parcel_deliveryDataSetTableAdapters.sendersTableAdapter();
            this.recipientsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.recipientsTableAdapter = new parcel_delivery.parcel_deliveryDataSetTableAdapters.recipientsTableAdapter();
            this.pickuppointsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pickup_pointsTableAdapter = new parcel_delivery.parcel_deliveryDataSetTableAdapters.pickup_pointsTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.parcel_deliveryDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.parcelsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sendersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.recipientsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pickuppointsBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // textBox3
            // 
            this.textBox3.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.sendersBindingSource, "sender_name", true));
            this.textBox3.Location = new System.Drawing.Point(11, 66);
            this.textBox3.Margin = new System.Windows.Forms.Padding(1);
            this.textBox3.Multiline = true;
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(203, 22);
            this.textBox3.TabIndex = 121;
            // 
            // textBox2
            // 
            this.textBox2.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.parcelsBindingSource, "tracking_number", true));
            this.textBox2.Location = new System.Drawing.Point(10, 27);
            this.textBox2.Margin = new System.Windows.Forms.Padding(1);
            this.textBox2.Multiline = true;
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(203, 22);
            this.textBox2.TabIndex = 120;
            // 
            // textBox1
            // 
            this.textBox1.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.parcelsBindingSource, "payment_method", true));
            this.textBox1.Location = new System.Drawing.Point(10, 139);
            this.textBox1.Margin = new System.Windows.Forms.Padding(1);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(203, 22);
            this.textBox1.TabIndex = 119;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(8, 125);
            this.label1.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 13);
            this.label1.TabIndex = 118;
            this.label1.Text = "Способ оплаты";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(8, 50);
            this.label3.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 117;
            this.label3.Text = "Отправитель";
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(217)))), ((int)(((byte)(178)))));
            this.button3.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button3.Location = new System.Drawing.Point(128, 252);
            this.button3.Margin = new System.Windows.Forms.Padding(1);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(85, 25);
            this.button3.TabIndex = 116;
            this.button3.Text = "Отмена";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(187)))), ((int)(((byte)(217)))), ((int)(((byte)(178)))));
            this.button2.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.button2.Location = new System.Drawing.Point(10, 252);
            this.button2.Margin = new System.Windows.Forms.Padding(1);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(85, 25);
            this.button2.TabIndex = 115;
            this.button2.Text = "Изменить";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // textBox6
            // 
            this.textBox6.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.parcelsBindingSource, "status", true));
            this.textBox6.Location = new System.Drawing.Point(10, 221);
            this.textBox6.Margin = new System.Windows.Forms.Padding(1);
            this.textBox6.Multiline = true;
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(203, 20);
            this.textBox6.TabIndex = 114;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(8, 208);
            this.label6.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 13);
            this.label6.TabIndex = 113;
            this.label6.Text = "Статус";
            // 
            // textBox5
            // 
            this.textBox5.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.pickuppointsBindingSource, "point_name", true));
            this.textBox5.Location = new System.Drawing.Point(10, 184);
            this.textBox5.Margin = new System.Windows.Forms.Padding(1);
            this.textBox5.Multiline = true;
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(203, 20);
            this.textBox5.TabIndex = 112;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(8, 169);
            this.label5.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 13);
            this.label5.TabIndex = 111;
            this.label5.Text = "Пункт выдачи";
            // 
            // textBox4
            // 
            this.textBox4.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.recipientsBindingSource, "first_name", true));
            this.textBox4.Location = new System.Drawing.Point(10, 103);
            this.textBox4.Margin = new System.Windows.Forms.Padding(1);
            this.textBox4.Multiline = true;
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(203, 20);
            this.textBox4.TabIndex = 110;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(8, 89);
            this.label4.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(66, 13);
            this.label4.TabIndex = 109;
            this.label4.Text = "Получатель";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(8, 11);
            this.label2.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 13);
            this.label2.TabIndex = 108;
            this.label2.Text = "Номер заказа";
            // 
            // parcel_deliveryDataSet
            // 
            this.parcel_deliveryDataSet.DataSetName = "parcel_deliveryDataSet";
            this.parcel_deliveryDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // parcelsBindingSource
            // 
            this.parcelsBindingSource.DataMember = "parcels";
            this.parcelsBindingSource.DataSource = this.parcel_deliveryDataSet;
            // 
            // parcelsTableAdapter
            // 
            this.parcelsTableAdapter.ClearBeforeFill = true;
            // 
            // sendersBindingSource
            // 
            this.sendersBindingSource.DataMember = "senders";
            this.sendersBindingSource.DataSource = this.parcel_deliveryDataSet;
            // 
            // sendersTableAdapter
            // 
            this.sendersTableAdapter.ClearBeforeFill = true;
            // 
            // recipientsBindingSource
            // 
            this.recipientsBindingSource.DataMember = "recipients";
            this.recipientsBindingSource.DataSource = this.parcel_deliveryDataSet;
            // 
            // recipientsTableAdapter
            // 
            this.recipientsTableAdapter.ClearBeforeFill = true;
            // 
            // pickuppointsBindingSource
            // 
            this.pickuppointsBindingSource.DataMember = "pickup_points";
            this.pickuppointsBindingSource.DataSource = this.parcel_deliveryDataSet;
            // 
            // pickup_pointsTableAdapter
            // 
            this.pickup_pointsTableAdapter.ClearBeforeFill = true;
            // 
            // FormaADD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(96)))), ((int)(((byte)(51)))));
            this.ClientSize = new System.Drawing.Size(242, 298);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.textBox6);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Name = "FormaADD";
            this.Text = "FormaADD";
            this.Load += new System.EventHandler(this.FormaADD_Load);
            ((System.ComponentModel.ISupportInitialize)(this.parcel_deliveryDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.parcelsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sendersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.recipientsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pickuppointsBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        public System.Windows.Forms.TextBox textBox3;
        public System.Windows.Forms.TextBox textBox2;
        public System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        public System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.Label label6;
        public System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Label label5;
        public System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private parcel_deliveryDataSet parcel_deliveryDataSet;
        private parcel_deliveryDataSetTableAdapters.parcelsTableAdapter parcelsTableAdapter;
        private System.Windows.Forms.BindingSource sendersBindingSource;
        private parcel_deliveryDataSetTableAdapters.sendersTableAdapter sendersTableAdapter;
        private System.Windows.Forms.BindingSource recipientsBindingSource;
        private parcel_deliveryDataSetTableAdapters.recipientsTableAdapter recipientsTableAdapter;
        private System.Windows.Forms.BindingSource pickuppointsBindingSource;
        private parcel_deliveryDataSetTableAdapters.pickup_pointsTableAdapter pickup_pointsTableAdapter;
        public System.Windows.Forms.BindingSource parcelsBindingSource;
    }
}