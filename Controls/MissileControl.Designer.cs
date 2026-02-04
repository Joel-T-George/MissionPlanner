namespace MissionPlanner.Controls
{
    partial class MissileControl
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.SuspendLayout();

            // ========== FLOW LAYOUT PANEL ==========
            this.mainFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.mainFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainFlow.AutoScroll = true;
            this.mainFlow.WrapContents = true; // allow wrapping to next line
            this.mainFlow.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight; 
            this.mainFlow.Location = new System.Drawing.Point(0, 0);
            this.mainFlow.Name = "mainFlow";
            this.mainFlow.Size = new System.Drawing.Size(1200, 800);

            // ================= CAMERA MODES =================
            this.groupCameraModes = new System.Windows.Forms.GroupBox();
            this.groupCameraModes.Text = "Camera Modes";
            this.groupCameraModes.Size = new System.Drawing.Size(350, 180);

            this.btnHold = new System.Windows.Forms.Button { Text = "Hold", Location = new System.Drawing.Point(10, 20) };
            this.btnStow = new System.Windows.Forms.Button { Text = "Stow", Location = new System.Drawing.Point(90, 20) };
            this.btnPilot = new System.Windows.Forms.Button { Text = "Pilot", Location = new System.Drawing.Point(170, 20) };
            this.btnNadir = new System.Windows.Forms.Button { Text = "Nadir", Location = new System.Drawing.Point(250, 20) };

            this.btnGRR = new System.Windows.Forms.Button { Text = "GRR", Location = new System.Drawing.Point(10, 50) };
            this.btnObservation = new System.Windows.Forms.Button { Text = "Observation", Location = new System.Drawing.Point(90, 50) };
            this.btnEPR = new System.Windows.Forms.Button { Text = "EPR", Location = new System.Drawing.Point(210, 50) };

            this.btn2DScan = new System.Windows.Forms.Button { Text = "2D Scan", Location = new System.Drawing.Point(10, 80) };
            this.btnNadirScan = new System.Windows.Forms.Button { Text = "Nadir Scan", Location = new System.Drawing.Point(110, 80) };

            this.btnCh0ATrack = new System.Windows.Forms.Button { Text = "Ch0 A Track", Location = new System.Drawing.Point(10, 110) };
            this.btnCh1ATrack = new System.Windows.Forms.Button { Text = "Ch1 A Track", Location = new System.Drawing.Point(110, 110) };

            this.btnMotorsOn = new System.Windows.Forms.Button { Text = "Motors On", Location = new System.Drawing.Point(10, 140) };
            this.btnMotorsOff = new System.Windows.Forms.Button { Text = "Motors Off", Location = new System.Drawing.Point(110, 140) };

            this.groupCameraModes.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnHold, this.btnStow, this.btnPilot, this.btnNadir,
                this.btnGRR, this.btnObservation, this.btnEPR,
                this.btn2DScan, this.btnNadirScan,
                this.btnCh0ATrack, this.btnCh1ATrack,
                this.btnMotorsOn, this.btnMotorsOff
            });

            // ================= CAMERA GIMBAL =================
            // this.groupCameraGimbal = new System.Windows.Forms.GroupBox();
            // this.groupCameraGimbal.Text = "Camera Gimbal";
            // this.groupCameraGimbal.Size = new System.Drawing.Size(300, 150);

            // // Add joystick panel
            // this.joystickPanel = new System.Windows.Forms.Panel();
            // this.joystickPanel.BackColor = System.Drawing.Color.White;
            // this.joystickPanel.Size = new System.Drawing.Size(150, 150);
            // this.joystickPanel.Location = new System.Drawing.Point(20, 30);
            // this.joystickPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // // Joystick knob
            // this.joystickKnob = new System.Windows.Forms.PictureBox();
            // this.joystickKnob.BackColor = System.Drawing.Color.DarkGray;
            // this.joystickKnob.Size = new System.Drawing.Size(40, 40);
            // this.joystickKnob.Location = new System.Drawing.Point(
            //     (this.joystickPanel.Width - 40) / 2,
            //     (this.joystickPanel.Height - 40) / 2
            // );
            // this.joystickKnob.Cursor = System.Windows.Forms.Cursors.Hand;

            // this.btnCameraJoystick = new System.Windows.Forms.Button { Text = "Camera Joystick Setup", Location = new System.Drawing.Point(20, 30), Size = new System.Drawing.Size(200, 30) };
            // this.btnSetFOV = new System.Windows.Forms.Button { Text = "Set FOV", Location = new System.Drawing.Point(20, 70) };

            // this.groupCameraGimbal.Controls.AddRange(new System.Windows.Forms.Control[] {
            //     this.btnCameraJoystick,this.btnSetFOV
            // });

            // ================= GENERAL =================
            this.groupGeneral = new System.Windows.Forms.GroupBox();
            this.groupGeneral.Text = "General";
            this.groupGeneral.Size = new System.Drawing.Size(250, 200);

            this.btnDay = new System.Windows.Forms.Button { Text = "Day", Location = new System.Drawing.Point(10, 20) };
            this.btnIR = new System.Windows.Forms.Button { Text = "IR", Location = new System.Drawing.Point(70, 20) };
            this.btnNIR = new System.Windows.Forms.Button { Text = "NIR", Location = new System.Drawing.Point(130, 20) };

            this.btnRetract = new System.Windows.Forms.Button { Text = "Retract", Location = new System.Drawing.Point(10, 50) };
            this.btnRetractBlockRelease = new System.Windows.Forms.Button { Text = "Retract Block Release", Location = new System.Drawing.Point(90, 50), Size = new System.Drawing.Size(140, 25) };

            this.btnEnRollDerot = new System.Windows.Forms.Button { Text = "En Roll Derot", Location = new System.Drawing.Point(10, 80) };
            this.btnDisRollDerot = new System.Windows.Forms.Button { Text = "Dis Roll Derot", Location = new System.Drawing.Point(120, 80) };

            this.btnEnGeoAvg = new System.Windows.Forms.Button { Text = "En Geo Avg", Location = new System.Drawing.Point(10, 110) };
            this.btnDisGeoAvg = new System.Windows.Forms.Button { Text = "Dis Geo Avg", Location = new System.Drawing.Point(120, 110) };

            this.groupGeneral.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnDay, this.btnIR, this.btnNIR, this.btnRetract,
                this.btnRetractBlockRelease, this.btnEnRollDerot, this.btnDisRollDerot,
                this.btnEnGeoAvg, this.btnDisGeoAvg
            });

            // ================= SMART TRACKER =================
            this.groupSmartTracker = new System.Windows.Forms.GroupBox();
            this.groupSmartTracker.Text = "SmarTracker";
            this.groupSmartTracker.Size = new System.Drawing.Size(200, 200);

            this.btnTrackUp = new System.Windows.Forms.Button { Text = "↑", Location = new System.Drawing.Point(70, 20) };
            this.btnTrackDown = new System.Windows.Forms.Button { Text = "↓", Location = new System.Drawing.Point(70, 100) };
            this.btnTrackLeft = new System.Windows.Forms.Button { Text = "←", Location = new System.Drawing.Point(20, 60) };
            this.btnTrackRight = new System.Windows.Forms.Button { Text = "→", Location = new System.Drawing.Point(120, 60) };
            this.btnTrackCenter = new System.Windows.Forms.Button { Text = "O", Location = new System.Drawing.Point(70, 60) };

            this.groupSmartTracker.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.btnTrackUp, this.btnTrackDown, this.btnTrackLeft, this.btnTrackRight, this.btnTrackCenter
            });

            // ================= EXTERNAL GPS =================
            this.groupExternalGPS = new System.Windows.Forms.GroupBox();
            this.groupExternalGPS.Text = "External GPS";
            this.groupExternalGPS.Size = new System.Drawing.Size(250, 100);

            this.chkEnableGPS = new System.Windows.Forms.CheckBox { Text = "Enable", Location = new System.Drawing.Point(10, 20) };
            this.chkAccurateCrossing = new System.Windows.Forms.CheckBox { Text = "Accurate Ground Crossing", Location = new System.Drawing.Point(10, 45), Size = new System.Drawing.Size(200, 20) };
            this.btnGPSReset = new System.Windows.Forms.Button { Text = "Reset", Location = new System.Drawing.Point(10, 70) };

            this.groupExternalGPS.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.chkEnableGPS, this.chkAccurateCrossing, this.btnGPSReset
            });

            // ================= TARGET INPUTS =================
            this.groupTargetInput = new System.Windows.Forms.GroupBox();
            this.groupTargetInput.Text = "Target Coordinates";
            this.groupTargetInput.Size = new System.Drawing.Size(300, 200);

            // Labels
            this.lblTarget1 = new System.Windows.Forms.Label { Text = "Target 1 Lat/Lon:", Location = new System.Drawing.Point(10, 20), AutoSize = true };
            this.lblTarget2 = new System.Windows.Forms.Label { Text = "Target 2 Lat/Lon:", Location = new System.Drawing.Point(10, 50), AutoSize = true };

            // TextBoxes
            this.txtLat1 = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(110, 20), Width = 60 };
            this.txtLon1 = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(180, 20), Width = 60 };
            this.txtLat2 = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(110, 50), Width = 60 };
            this.txtLon2 = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(180, 50), Width = 60 };

            // Button
            this.btnCalculateDoOff = new System.Windows.Forms.Button { Text = "Calculate DO-OFF", Location = new System.Drawing.Point(10, 80), Size = new System.Drawing.Size(150, 30) };
            this.btnCalculateDoOff.Click += BtnCalculateDoOff_Click;

            // Labels for DO-OFF
            this.lblIBLX = new System.Windows.Forms.Label { Text = "DOOAF X: 0 m", Location = new System.Drawing.Point(10, 120), AutoSize = true };
            this.lblIBLY = new System.Windows.Forms.Label { Text = "DOOAF Y: 0 m", Location = new System.Drawing.Point(120, 120), AutoSize = true };
            this.lblDistance = new System.Windows.Forms.Label { Text = "Distance: 0 m", Location = new System.Drawing.Point(10, 140), AutoSize = true };

            // Add to Target Input Group
            this.groupTargetInput.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblIBLX, this.lblIBLY, this.lblDistance });


            // Add controls to group
            this.groupTargetInput.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTarget1, this.txtLat1, this.txtLon1,
                this.lblTarget2, this.txtLat2, this.txtLon2,
                this.btnCalculateDoOff
            });


            // ================= ADD GROUPS TO FLOW =================
            this.mainFlow.Controls.Add(this.groupCameraModes);
            // this.mainFlow.Controls.Add(this.groupCameraGimbal);
            this.mainFlow.Controls.Add(this.groupGeneral);
            this.mainFlow.Controls.Add(this.groupSmartTracker);
            this.mainFlow.Controls.Add(this.groupExternalGPS);
            this.mainFlow.Controls.Add(this.groupTargetInput);

            // ================= ADD TO FORM =================
            this.Controls.Add(this.mainFlow);

            this.Text = "Missile Control";
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel mainFlow;

        // Camera Modes
        private System.Windows.Forms.GroupBox groupCameraModes;
        private System.Windows.Forms.Button btnHold;
        private System.Windows.Forms.Button btnStow;
        private System.Windows.Forms.Button btnPilot;
        private System.Windows.Forms.Button btnNadir;
        private System.Windows.Forms.Button btnGRR;
        private System.Windows.Forms.Button btnObservation;
        private System.Windows.Forms.Button btnEPR;
        private System.Windows.Forms.Button btn2DScan;
        private System.Windows.Forms.Button btnNadirScan;
        private System.Windows.Forms.Button btnCh0ATrack;
        private System.Windows.Forms.Button btnCh1ATrack;
        private System.Windows.Forms.Button btnMotorsOn;
        private System.Windows.Forms.Button btnMotorsOff;

        private System.Windows.Forms.Label lblIBLX;
private System.Windows.Forms.Label lblIBLY;
private System.Windows.Forms.Label lblDistance;

        // Camera Gimbal
        private System.Windows.Forms.GroupBox groupCameraGimbal;
        private System.Windows.Forms.Button btnCameraJoystick;
        private System.Windows.Forms.Button btnSetFOV;
        private System.Windows.Forms.PictureBox joystickKnob;
        private System.Windows.Forms.Panel joystickPanel;

        // General
        private System.Windows.Forms.GroupBox groupGeneral;
        private System.Windows.Forms.Button btnDay;
        private System.Windows.Forms.Button btnIR;
        private System.Windows.Forms.Button btnNIR;
        private System.Windows.Forms.Button btnRetract;
        private System.Windows.Forms.Button btnRetractBlockRelease;
        private System.Windows.Forms.Button btnEnRollDerot;
        private System.Windows.Forms.Button btnDisRollDerot;
        private System.Windows.Forms.Button btnEnGeoAvg;
        private System.Windows.Forms.Button btnDisGeoAvg;

        // Smart Tracker
        private System.Windows.Forms.GroupBox groupSmartTracker;
        private System.Windows.Forms.Button btnTrackUp;
        private System.Windows.Forms.Button btnTrackDown;
        private System.Windows.Forms.Button btnTrackLeft;
        private System.Windows.Forms.Button btnTrackRight;
        private System.Windows.Forms.Button btnTrackCenter;

        // External GPS
        private System.Windows.Forms.GroupBox groupExternalGPS;
        private System.Windows.Forms.CheckBox chkEnableGPS;
        private System.Windows.Forms.CheckBox chkAccurateCrossing;
        private System.Windows.Forms.Button btnGPSReset;

        // Target input controls
        private System.Windows.Forms.GroupBox groupTargetInput;
        private System.Windows.Forms.Label lblTarget1;
        private System.Windows.Forms.Label lblTarget2;
        private System.Windows.Forms.TextBox txtLat1;
        private System.Windows.Forms.TextBox txtLon1;
        private System.Windows.Forms.TextBox txtLat2;
        private System.Windows.Forms.TextBox txtLon2;
        private System.Windows.Forms.Button btnCalculateDoOff;

    }
}