namespace DVLD.Vehicles.Controls
{
    partial class ctrlVehiclesCard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.ll = new System.Windows.Forms.Label();
            this.d = new System.Windows.Forms.Label();
            this.sd = new System.Windows.Forms.Label();
            this.lblVehicleID = new System.Windows.Forms.Label();
            this.s = new System.Windows.Forms.Label();
            this.l = new System.Windows.Forms.Label();
            this.lblPlateNumber = new System.Windows.Forms.Label();
            this.lblVehicleType = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblModel = new System.Windows.Forms.Label();
            this.llEditVehicleInfo = new System.Windows.Forms.LinkLabel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.pbVehicleImage = new System.Windows.Forms.PictureBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbVehicleImage)).BeginInit();
            this.SuspendLayout();
            // 
            // ll
            // 
            this.ll.AutoSize = true;
            this.ll.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.ll.Location = new System.Drawing.Point(16, 72);
            this.ll.Name = "ll";
            this.ll.Size = new System.Drawing.Size(180, 29);
            this.ll.TabIndex = 142;
            this.ll.Text = "Plate Number:";
            // 
            // d
            // 
            this.d.AutoSize = true;
            this.d.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.d.Location = new System.Drawing.Point(16, 109);
            this.d.Name = "d";
            this.d.Size = new System.Drawing.Size(173, 29);
            this.d.TabIndex = 143;
            this.d.Text = "Vehicle Type:";
            // 
            // sd
            // 
            this.sd.AutoSize = true;
            this.sd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.sd.Location = new System.Drawing.Point(16, 183);
            this.sd.Name = "sd";
            this.sd.Size = new System.Drawing.Size(92, 29);
            this.sd.TabIndex = 146;
            this.sd.Text = "Status:";
            // 
            // lblVehicleID
            // 
            this.lblVehicleID.AutoSize = true;
            this.lblVehicleID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblVehicleID.Location = new System.Drawing.Point(205, 39);
            this.lblVehicleID.Name = "lblVehicleID";
            this.lblVehicleID.Size = new System.Drawing.Size(75, 29);
            this.lblVehicleID.TabIndex = 155;
            this.lblVehicleID.Text = "[????]";
            // 
            // s
            // 
            this.s.AutoSize = true;
            this.s.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.s.Location = new System.Drawing.Point(16, 146);
            this.s.Name = "s";
            this.s.Size = new System.Drawing.Size(93, 29);
            this.s.TabIndex = 157;
            this.s.Text = "Model:";
            // 
            // l
            // 
            this.l.AutoSize = true;
            this.l.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.l.Location = new System.Drawing.Point(16, 39);
            this.l.Name = "l";
            this.l.Size = new System.Drawing.Size(146, 29);
            this.l.TabIndex = 141;
            this.l.Text = "Vehicle ID :";
            // 
            // lblPlateNumber
            // 
            this.lblPlateNumber.AutoSize = true;
            this.lblPlateNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblPlateNumber.Location = new System.Drawing.Point(205, 72);
            this.lblPlateNumber.Name = "lblPlateNumber";
            this.lblPlateNumber.Size = new System.Drawing.Size(81, 29);
            this.lblPlateNumber.TabIndex = 159;
            this.lblPlateNumber.Text = "[????]";
            // 
            // lblVehicleType
            // 
            this.lblVehicleType.AutoSize = true;
            this.lblVehicleType.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblVehicleType.Location = new System.Drawing.Point(205, 108);
            this.lblVehicleType.Name = "lblVehicleType";
            this.lblVehicleType.Size = new System.Drawing.Size(75, 29);
            this.lblVehicleType.TabIndex = 160;
            this.lblVehicleType.Text = "[????]";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblStatus.Location = new System.Drawing.Point(205, 180);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(75, 29);
            this.lblStatus.TabIndex = 161;
            this.lblStatus.Text = "[????]";
            // 
            // lblModel
            // 
            this.lblModel.AutoSize = true;
            this.lblModel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lblModel.Location = new System.Drawing.Point(205, 143);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(75, 29);
            this.lblModel.TabIndex = 163;
            this.lblModel.Text = "[????]";
            // 
            // llEditVehicleInfo
            // 
            this.llEditVehicleInfo.AutoSize = true;
            this.llEditVehicleInfo.Enabled = false;
            this.llEditVehicleInfo.Location = new System.Drawing.Point(616, 39);
            this.llEditVehicleInfo.Name = "llEditVehicleInfo";
            this.llEditVehicleInfo.Size = new System.Drawing.Size(186, 29);
            this.llEditVehicleInfo.TabIndex = 167;
            this.llEditVehicleInfo.TabStop = true;
            this.llEditVehicleInfo.Text = "Edit Vehicle Info";
            this.llEditVehicleInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llEditVehicleInfo_LinkClicked);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.llEditVehicleInfo);
            this.groupBox1.Controls.Add(this.lblModel);
            this.groupBox1.Controls.Add(this.lblStatus);
            this.groupBox1.Controls.Add(this.lblVehicleType);
            this.groupBox1.Controls.Add(this.lblPlateNumber);
            this.groupBox1.Controls.Add(this.l);
            this.groupBox1.Controls.Add(this.s);
            this.groupBox1.Controls.Add(this.lblVehicleID);
            this.groupBox1.Controls.Add(this.sd);
            this.groupBox1.Controls.Add(this.d);
            this.groupBox1.Controls.Add(this.ll);
            this.groupBox1.Controls.Add(this.pbVehicleImage);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.groupBox1.Location = new System.Drawing.Point(10, 14);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(820, 289);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Vehicles Information";
            // 
            // pbVehicleImage
            // 
            this.pbVehicleImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbVehicleImage.Image = global::DVLD.Properties.Resources.icons8_car_50;
            this.pbVehicleImage.Location = new System.Drawing.Point(621, 81);
            this.pbVehicleImage.Name = "pbVehicleImage";
            this.pbVehicleImage.Size = new System.Drawing.Size(169, 167);
            this.pbVehicleImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbVehicleImage.TabIndex = 140;
            this.pbVehicleImage.TabStop = false;
            // 
            // ctrlVehiclesCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Name = "ctrlVehiclesCard";
            this.Size = new System.Drawing.Size(947, 399);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbVehicleImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pbVehicleImage;
        private System.Windows.Forms.Label ll;
        private System.Windows.Forms.Label d;
        private System.Windows.Forms.Label sd;
        private System.Windows.Forms.Label lblVehicleID;
        private System.Windows.Forms.Label s;
        private System.Windows.Forms.Label l;
        private System.Windows.Forms.Label lblPlateNumber;
        private System.Windows.Forms.Label lblVehicleType;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.LinkLabel llEditVehicleInfo;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}