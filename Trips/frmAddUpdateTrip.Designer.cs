namespace DVLD.Trips
{
    partial class frmAddUpdateTrip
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
            this.tcTripInfo = new System.Windows.Forms.TabControl();
            this.tpTrucks = new System.Windows.Forms.TabPage();
            this.btnNextToPeople = new System.Windows.Forms.Button();
            this.tpPeople = new System.Windows.Forms.TabPage();
            this.btnNextToTripInfo = new System.Windows.Forms.Button();
            this.ctrlPersonCardWithFilter1 = new DVLD.Controls.ctrlPersonCardWithFilter();
            this.tpTripInfo = new System.Windows.Forms.TabPage();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtDestination = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.chkIsCompleted = new System.Windows.Forms.CheckBox();
            this.dtpExpectedArrivalDate = new System.Windows.Forms.DateTimePicker();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpDepartureDate = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.txtStartLocation = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTripID = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.ctrlVehicleCardWithFilter1 = new DVLD.Vehicles.Controls.ctrlVehiclesCardWithFilter();
            this.tcTripInfo.SuspendLayout();
            this.tpTrucks.SuspendLayout();
            this.tpPeople.SuspendLayout();
            this.tpTripInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // tcTripInfo
            // 
            this.tcTripInfo.Controls.Add(this.tpTrucks);
            this.tcTripInfo.Controls.Add(this.tpPeople);
            this.tcTripInfo.Controls.Add(this.tpTripInfo);
            this.tcTripInfo.Location = new System.Drawing.Point(12, 97);
            this.tcTripInfo.Name = "tcTripInfo";
            this.tcTripInfo.SelectedIndex = 0;
            this.tcTripInfo.Size = new System.Drawing.Size(895, 498);
            this.tcTripInfo.TabIndex = 117;
            // 
            // tpTrucks
            // 
            this.tpTrucks.BackColor = System.Drawing.Color.White;
            this.tpTrucks.Controls.Add(this.btnNextToPeople);
            this.tpTrucks.Controls.Add(this.ctrlVehicleCardWithFilter1);
            this.tpTrucks.Location = new System.Drawing.Point(4, 38);
            this.tpTrucks.Name = "tpTrucks";
            this.tpTrucks.Padding = new System.Windows.Forms.Padding(3);
            this.tpTrucks.Size = new System.Drawing.Size(887, 456);
            this.tpTrucks.TabIndex = 0;
            this.tpTrucks.Text = "Trucks";
            // 
            // btnNextToPeople
            // 
            this.btnNextToPeople.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnNextToPeople.Image = global::DVLD.Properties.Resources.Next_32;
            this.btnNextToPeople.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNextToPeople.Location = new System.Drawing.Point(744, 413);
            this.btnNextToPeople.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnNextToPeople.Name = "btnNextToPeople";
            this.btnNextToPeople.Size = new System.Drawing.Size(126, 37);
            this.btnNextToPeople.TabIndex = 119;
            this.btnNextToPeople.Text = "Next";
            this.btnNextToPeople.UseVisualStyleBackColor = true;
            this.btnNextToPeople.Click += new System.EventHandler(this.btnNextToPeople_Click);
            // 
            // tpPeople
            // 
            this.tpPeople.BackColor = System.Drawing.Color.White;
            this.tpPeople.Controls.Add(this.btnNextToTripInfo);
            this.tpPeople.Controls.Add(this.ctrlPersonCardWithFilter1);
            this.tpPeople.Location = new System.Drawing.Point(4, 38);
            this.tpPeople.Name = "tpPeople";
            this.tpPeople.Padding = new System.Windows.Forms.Padding(3);
            this.tpPeople.Size = new System.Drawing.Size(887, 456);
            this.tpPeople.TabIndex = 1;
            this.tpPeople.Text = "People";
            // 
            // btnNextToTripInfo
            // 
            this.btnNextToTripInfo.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnNextToTripInfo.Image = global::DVLD.Properties.Resources.Next_32;
            this.btnNextToTripInfo.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNextToTripInfo.Location = new System.Drawing.Point(744, 413);
            this.btnNextToTripInfo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnNextToTripInfo.Name = "btnNextToTripInfo";
            this.btnNextToTripInfo.Size = new System.Drawing.Size(126, 37);
            this.btnNextToTripInfo.TabIndex = 119;
            this.btnNextToTripInfo.Text = "Next";
            this.btnNextToTripInfo.UseVisualStyleBackColor = true;
            this.btnNextToTripInfo.Click += new System.EventHandler(this.btnNextToTripInfo_Click);
            // 
            // ctrlPersonCardWithFilter1
            // 
            this.ctrlPersonCardWithFilter1.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.ctrlPersonCardWithFilter1.BackColor = System.Drawing.Color.White;
            this.ctrlPersonCardWithFilter1.FilterEnabled = true;
            this.ctrlPersonCardWithFilter1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrlPersonCardWithFilter1.Location = new System.Drawing.Point(6, 6);
            this.ctrlPersonCardWithFilter1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.ctrlPersonCardWithFilter1.Name = "ctrlPersonCardWithFilter1";
            this.ctrlPersonCardWithFilter1.ShowAddPerson = true;
            this.ctrlPersonCardWithFilter1.Size = new System.Drawing.Size(875, 400);
            this.ctrlPersonCardWithFilter1.TabIndex = 0;
            // 
            // tpTripInfo
            // 
            this.tpTripInfo.BackColor = System.Drawing.Color.White;
            this.tpTripInfo.Controls.Add(this.txtNotes);
            this.tpTripInfo.Controls.Add(this.label7);
            this.tpTripInfo.Controls.Add(this.txtDestination);
            this.tpTripInfo.Controls.Add(this.label6);
            this.tpTripInfo.Controls.Add(this.chkIsCompleted);
            this.tpTripInfo.Controls.Add(this.dtpExpectedArrivalDate);
            this.tpTripInfo.Controls.Add(this.label5);
            this.tpTripInfo.Controls.Add(this.dtpDepartureDate);
            this.tpTripInfo.Controls.Add(this.label4);
            this.tpTripInfo.Controls.Add(this.txtStartLocation);
            this.tpTripInfo.Controls.Add(this.label3);
            this.tpTripInfo.Controls.Add(this.lblTripID);
            this.tpTripInfo.Controls.Add(this.label2);
            this.tpTripInfo.Controls.Add(this.label22);
            this.tpTripInfo.Location = new System.Drawing.Point(4, 38);
            this.tpTripInfo.Name = "tpTripInfo";
            this.tpTripInfo.Padding = new System.Windows.Forms.Padding(3);
            this.tpTripInfo.Size = new System.Drawing.Size(887, 456);
            this.tpTripInfo.TabIndex = 2;
            this.tpTripInfo.Text = "Trip Information";
            // 
            // txtNotes
            // 
            this.txtNotes.Location = new System.Drawing.Point(233, 310);
            this.txtNotes.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtNotes.MaxLength = 500;
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(400, 120);
            this.txtNotes.TabIndex = 7;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(30, 313);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(89, 29);
            this.label7.TabIndex = 96;
            this.label7.Text = "Notes:";
            // 
            // txtDestination
            // 
            this.txtDestination.Location = new System.Drawing.Point(233, 265);
            this.txtDestination.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtDestination.MaxLength = 100;
            this.txtDestination.Name = "txtDestination";
            this.txtDestination.Size = new System.Drawing.Size(250, 35);
            this.txtDestination.TabIndex = 3;
            this.txtDestination.Validating += new System.ComponentModel.CancelEventHandler(this.txtDestination_Validating);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(30, 268);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(151, 29);
            this.label6.TabIndex = 95;
            this.label6.Text = "Destination:";
            // 
            // chkIsCompleted
            // 
            this.chkIsCompleted.AutoSize = true;
            this.chkIsCompleted.Location = new System.Drawing.Point(233, 220);
            this.chkIsCompleted.Name = "chkIsCompleted";
            this.chkIsCompleted.Size = new System.Drawing.Size(182, 33);
            this.chkIsCompleted.TabIndex = 6;
            this.chkIsCompleted.Text = "Is Completed";
            this.chkIsCompleted.UseVisualStyleBackColor = true;
            // 
            // dtpExpectedArrivalDate
            // 
            this.dtpExpectedArrivalDate.Location = new System.Drawing.Point(233, 175);
            this.dtpExpectedArrivalDate.Name = "dtpExpectedArrivalDate";
            this.dtpExpectedArrivalDate.Size = new System.Drawing.Size(300, 35);
            this.dtpExpectedArrivalDate.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(30, 178);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(177, 29);
            this.label5.TabIndex = 94;
            this.label5.Text = "Expected Arr.:";
            // 
            // dtpDepartureDate
            // 
            this.dtpDepartureDate.Location = new System.Drawing.Point(233, 130);
            this.dtpDepartureDate.Name = "dtpDepartureDate";
            this.dtpDepartureDate.Size = new System.Drawing.Size(300, 35);
            this.dtpDepartureDate.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(30, 133);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(136, 29);
            this.label4.TabIndex = 93;
            this.label4.Text = "Departure:";
            // 
            // txtStartLocation
            // 
            this.txtStartLocation.Location = new System.Drawing.Point(233, 85);
            this.txtStartLocation.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtStartLocation.MaxLength = 100;
            this.txtStartLocation.Name = "txtStartLocation";
            this.txtStartLocation.Size = new System.Drawing.Size(250, 35);
            this.txtStartLocation.TabIndex = 2;
            this.txtStartLocation.Validating += new System.ComponentModel.CancelEventHandler(this.txtStartLocation_Validating);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(30, 88);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(180, 29);
            this.label3.TabIndex = 92;
            this.label3.Text = "Start Location:";
            // 
            // lblTripID
            // 
            this.lblTripID.AutoSize = true;
            this.lblTripID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTripID.Location = new System.Drawing.Point(233, 40);
            this.lblTripID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTripID.Name = "lblTripID";
            this.lblTripID.Size = new System.Drawing.Size(56, 29);
            this.lblTripID.TabIndex = 104;
            this.lblTripID.Text = "N/A";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(30, 40);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 29);
            this.label2.TabIndex = 91;
            this.label2.Text = "Trip ID:";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(19, 44);
            this.label22.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(0, 29);
            this.label22.TabIndex = 103;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblTitle.Location = new System.Drawing.Point(12, 35);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(895, 39);
            this.lblTitle.TabIndex = 118;
            this.lblTitle.Text = "Add New Trip";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // btnSave
            // 
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Image = global::DVLD.Properties.Resources.Save_32;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(777, 603);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(126, 37);
            this.btnSave.TabIndex = 112;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(643, 603);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(126, 37);
            this.btnClose.TabIndex = 113;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ctrlVehicleCardWithFilter1
            // 
            this.ctrlVehicleCardWithFilter1.BackColor = System.Drawing.Color.White;
            this.ctrlVehicleCardWithFilter1.FilterEnabled = true;
            this.ctrlVehicleCardWithFilter1.Location = new System.Drawing.Point(6, 6);
            this.ctrlVehicleCardWithFilter1.Name = "ctrlVehicleCardWithFilter1";
            this.ctrlVehicleCardWithFilter1.Size = new System.Drawing.Size(875, 400);
            this.ctrlVehicleCardWithFilter1.TabIndex = 0;
            // 
            // frmAddUpdateTrip
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(14F, 29F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(920, 668);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.tcTripInfo);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAddUpdateTrip";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add/Update Trip";
            this.Load += new System.EventHandler(this.frmAddUpdateTrip_Load);
            this.tcTripInfo.ResumeLayout(false);
            this.tpTrucks.ResumeLayout(false);
            this.tpPeople.ResumeLayout(false);
            this.tpTripInfo.ResumeLayout(false);
            this.tpTripInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TabControl tcTripInfo;
        private System.Windows.Forms.TabPage tpTrucks;
        private System.Windows.Forms.TabPage tpPeople;
        private System.Windows.Forms.TabPage tpTripInfo;
        private System.Windows.Forms.Button btnNextToPeople;
        private System.Windows.Forms.Button btnNextToTripInfo;
        private DVLD.Controls.ctrlPersonCardWithFilter ctrlPersonCardWithFilter1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblTripID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtStartLocation;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpDepartureDate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpExpectedArrivalDate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox chkIsCompleted;
        private System.Windows.Forms.TextBox txtDestination;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label22;
        private Vehicles.Controls.ctrlVehiclesCardWithFilter ctrlVehicleCardWithFilter1;
    }
}
