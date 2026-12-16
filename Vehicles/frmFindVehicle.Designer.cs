namespace DVLD.Vehicles
{
    partial class frmFindVehicle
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
            this.ctrlVehiclesCardWithFilter1 = new DVLD.Vehicles.Controls.ctrlVehiclesCardWithFilter();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ctrlVehiclesCardWithFilter1
            // 
            this.ctrlVehiclesCardWithFilter1.FilterEnabled = true;
            this.ctrlVehiclesCardWithFilter1.Location = new System.Drawing.Point(-23, 12);
            this.ctrlVehiclesCardWithFilter1.Name = "ctrlVehiclesCardWithFilter1";
            this.ctrlVehiclesCardWithFilter1.Size = new System.Drawing.Size(864, 422);
            this.ctrlVehiclesCardWithFilter1.TabIndex = 117;
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(677, 442);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(126, 37);
            this.btnClose.TabIndex = 116;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // frmFindVehicle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(836, 493);
            this.Controls.Add(this.ctrlVehiclesCardWithFilter1);
            this.Controls.Add(this.btnClose);
            this.Name = "frmFindVehicle";
            this.Text = "frmFindVehicle";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private Controls.ctrlVehiclesCardWithFilter ctrlVehiclesCardWithFilter1;
    }
}