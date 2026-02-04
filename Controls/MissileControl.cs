using System;
using System.Windows.Forms;
using System.Drawing;



namespace MissionPlanner.Controls
{
    public partial class MissileControl : UserControl
    {


        private bool joystickDragging = false;
        private System.Drawing.Point joystickCenter;
        public MissileControl()
        {
            InitializeComponent();

            // ================== CAMERA MODES ==================
            btnHold.Click += btnHold_Click;
            btnStow.Click += btnStow_Click;
            btnPilot.Click += btnPilot_Click;
            btnNadir.Click += btnNadir_Click;
            btnGRR.Click += btnGRR_Click;
            btnObservation.Click += btnObservation_Click;
            btnEPR.Click += btnEPR_Click;
            btn2DScan.Click += btn2DScan_Click;
            btnNadirScan.Click += btnNadirScan_Click;
            btnCh0ATrack.Click += btnCh0ATrack_Click;
            btnCh1ATrack.Click += btnCh1ATrack_Click;
            btnMotorsOn.Click += btnMotorsOn_Click;
            btnMotorsOff.Click += btnMotorsOff_Click;

            // ================== CAMERA GIMBAL ==================
            // btnCameraJoystick.Click += btnCameraJoystick_Click;
            // btnSetFOV.Click += btnSetFOV_Click;

            // ================== GENERAL ==================
            btnDay.Click += btnDay_Click;
            btnIR.Click += btnIR_Click;
            btnNIR.Click += btnNIR_Click;
            btnRetract.Click += btnRetract_Click;
            btnRetractBlockRelease.Click += btnRetractBlockRelease_Click;
            btnEnRollDerot.Click += btnEnRollDerot_Click;
            btnDisRollDerot.Click += btnDisRollDerot_Click;
            btnEnGeoAvg.Click += btnEnGeoAvg_Click;
            btnDisGeoAvg.Click += btnDisGeoAvg_Click;

            // ================== SMART TRACKER ==================
            btnTrackUp.Click += btnTrackUp_Click;
            btnTrackDown.Click += btnTrackDown_Click;
            btnTrackLeft.Click += btnTrackLeft_Click;
            btnTrackRight.Click += btnTrackRight_Click;
            btnTrackCenter.Click += btnTrackCenter_Click;

            // ================== EXTERNAL GPS ==================
            chkEnableGPS.CheckedChanged += chkEnableGPS_CheckedChanged;
            chkAccurateCrossing.CheckedChanged += chkAccurateCrossing_CheckedChanged;
            btnGPSReset.Click += btnGPSReset_Click;
            // InitializeJoystick();

            btnCalculateDoOff.Click += BtnCalculateDoOff_Click;

        }

       private void BtnCalculateDoOff_Click(object sender, EventArgs e)
{
    // Parse Drone coordinates
    if (!double.TryParse(txtLat1.Text, out double droneLat) ||
        !double.TryParse(txtLon1.Text, out double droneLon))
    {
        MessageBox.Show("Invalid Drone Lat/Lon!");
        return;
    }

    // Parse Target coordinates
    if (!double.TryParse(txtLat2.Text, out double targetLat) ||
        !double.TryParse(txtLon2.Text, out double targetLon))
    {
        MessageBox.Show("Invalid Target Lat/Lon!");
        return;
    }

    // Calculate DO-OFF (east, north)
    var doOffVal = latlon_to_xy_approx(droneLat, droneLon, targetLat, targetLon);
    double iblx = doOffVal[0];
    double ibly = doOffVal[1];

    // Distance calculation
    var (distance, _) = DistanceAndBearing(droneLat, droneLon, targetLat, targetLon);

    // Update labels
    lblIBLX.Text = $"DOOAF X: {iblx:F2} m";
    lblIBLY.Text = $"DOOAF Y: {ibly:F2} m";
    lblDistance.Text = $"Distance: {distance:F2} m";
}


        public static (double distance, double bearingDegrees) DistanceAndBearing(double homeLatitude, double homeLongitude, double destinationLatitude, double destinationLongitude)
        {
            const double R = 6371000; // Radius of Earth in meters

            double rlat1 = homeLatitude * Math.PI / 180.0;
            double rlat2 = destinationLatitude * Math.PI / 180.0;
            double dlat = (destinationLatitude - homeLatitude) * Math.PI / 180.0;
            double dlon = (destinationLongitude - homeLongitude) * Math.PI / 180.0;

            // Haversine formula
            double a = Math.Sin(dlat / 2) * Math.Sin(dlat / 2) +
                    Math.Cos(rlat1) * Math.Cos(rlat2) *
                    Math.Sin(dlon / 2) * Math.Sin(dlon / 2);

            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            double distance = R * c;

            // Bearing calculation
            double y = Math.Sin(dlon) * Math.Cos(rlat2);
            double x = Math.Cos(rlat1) * Math.Sin(rlat2) -
                    Math.Sin(rlat1) * Math.Cos(rlat2) * Math.Cos(dlon);

            double targetbearing = Math.Atan2(y, x);
            Console.WriteLine("Target Bearingggggg {0}", targetbearing);
            double bearingDegrees = (targetbearing * 180.0 / Math.PI + 360) % 360; // Normalize to 0–360°

            return (distance, bearingDegrees);
        }

         public double[] latlon_to_xy_approx(double lat1, double lon1, double lat2, double lon2)
        {
            double PI = 3.14159265358979323846;
            double R = 6378137.0;
            double phi1 = lat1 * PI / 180.0;
            double phi2 = lat2 * PI / 180.0;
            double dphi = phi2 - phi1;
            double dlambda = (lon2 - lon1) * PI / 180.0;
            double mean_phi = 0.5 * (phi1 + phi2);

            double north = R * dphi;
            double east = R * Math.Cos(mean_phi) * dlambda;

            return new double[] { east, north };
        }


        // ================== CAMERA MODES ==================
        private void btnHold_Click(object sender, EventArgs e)
        {
              MainV2.comPort.doCommand((byte)MainV2.comPort.sysidcurrent, (byte)MainV2.comPort.compidcurrent,
                    MAVLink.MAV_CMD.DO_DIGICAM_CONTROL, 0, 2, 0, 0, 0, 0,0);
            
        }
        private void btnStow_Click(object sender, EventArgs e)
        {
              MainV2.comPort.doCommand((byte)MainV2.comPort.sysidcurrent, (byte)MainV2.comPort.compidcurrent,
                    MAVLink.MAV_CMD.DO_DIGICAM_CONTROL, 0, 0, 0, 0, 0, 0,0);
        } 
        private void btnPilot_Click(object sender, EventArgs e)
        {
              MainV2.comPort.doCommand((byte)MainV2.comPort.sysidcurrent, (byte)MainV2.comPort.compidcurrent,
                    MAVLink.MAV_CMD.DO_DIGICAM_CONTROL, 0, 1, 0, 0, 0, 0,0);
            
        } 
        private void btnNadir_Click(object sender, EventArgs e)
        {
              MainV2.comPort.doCommand((byte)MainV2.comPort.sysidcurrent, (byte)MainV2.comPort.compidcurrent,
                    MAVLink.MAV_CMD.DO_DIGICAM_CONTROL, 0, 10, 0, 0, 0, 0,0);
        }
        private void btnGRR_Click(object sender, EventArgs e)
        {
              MainV2.comPort.doCommand((byte)MainV2.comPort.sysidcurrent, (byte)MainV2.comPort.compidcurrent,
                    MAVLink.MAV_CMD.DO_DIGICAM_CONTROL, 0, 6, 0, 0, 0, 0,0);
        }
        private void btnObservation_Click(object sender, EventArgs e)
        {
            MainV2.comPort.doCommand((byte)MainV2.comPort.sysidcurrent, (byte)MainV2.comPort.compidcurrent,
                    MAVLink.MAV_CMD.DO_DIGICAM_CONTROL, 0, 3, 0, 0, 0, 0,0);
        }
        private void btnEPR_Click(object sender, EventArgs e)
        {
            MainV2.comPort.doCommand((byte)MainV2.comPort.sysidcurrent, (byte)MainV2.comPort.compidcurrent,
                    MAVLink.MAV_CMD.DO_DIGICAM_CONTROL, 0, 8, 0, 0, 0, 0,0);
        }
        private void btn2DScan_Click(object sender, EventArgs e){
            MainV2.comPort.doCommand((byte)MainV2.comPort.sysidcurrent, (byte)MainV2.comPort.compidcurrent,
                    MAVLink.MAV_CMD.DO_DIGICAM_CONTROL, 0, 11, 0, 0, 0, 0,0);
            
        }
        private void btnNadirScan_Click(object sender, EventArgs e)
        {
            MainV2.comPort.doCommand((byte)MainV2.comPort.sysidcurrent, (byte)MainV2.comPort.compidcurrent,
                    MAVLink.MAV_CMD.DO_DIGICAM_CONTROL, 0, 10, 0, 0, 0, 0,0);
        }
        private void btnCh0ATrack_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Not Added Command"); 
        }
        private void btnCh1ATrack_Click(object sender, EventArgs e){
            Console.WriteLine("Not Added Command"); 
            
        }
        private void btnMotorsOn_Click(object sender, EventArgs e)
        {
          Console.WriteLine("Not Added Command");   
        }
        private void btnMotorsOff_Click(object sender, EventArgs e)
        {
            Console.WriteLine("Not Added Command");    
        }

        // ================== CAMERA GIMBAL ==================
        // private void btnCameraJoystick_Click(object sender, EventArgs e) => MessageBox.Show("Camera Joystick Setup");
        // private void btnSetFOV_Click(object sender, EventArgs e) => MessageBox.Show("Set Field of View");

        // ================== GENERAL ==================
        private void btnDay_Click(object sender, EventArgs e)
        {
             MainV2.comPort.doCommand((byte)MainV2.comPort.sysidcurrent, (byte)MainV2.comPort.compidcurrent,
                    MAVLink.MAV_CMD.DO_DIGICAM_CONTROL, 3, 0, 0, 0, 0, 0,0);
            
        }
        private void btnIR_Click(object sender, EventArgs e)
        {
             MainV2.comPort.doCommand((byte)MainV2.comPort.sysidcurrent, (byte)MainV2.comPort.compidcurrent,
                    MAVLink.MAV_CMD.DO_DIGICAM_CONTROL, 3, 1, 0, 0, 0, 0,0);
            
        }
        private void btnNIR_Click(object sender, EventArgs e)
        {
             MainV2.comPort.doCommand((byte)MainV2.comPort.sysidcurrent, (byte)MainV2.comPort.compidcurrent,
                    MAVLink.MAV_CMD.DO_DIGICAM_CONTROL, 3, 2, 0, 0, 0, 0,0);
            
        }
        private void btnRetract_Click(object sender, EventArgs e) => MessageBox.Show("Retract Activated");
        private void btnRetractBlockRelease_Click(object sender, EventArgs e) => MessageBox.Show("Retract Block Released");
        private void btnEnRollDerot_Click(object sender, EventArgs e) => MessageBox.Show("Roll Derotation Enabled");
        private void btnDisRollDerot_Click(object sender, EventArgs e) => MessageBox.Show("Roll Derotation Disabled");
        private void btnEnGeoAvg_Click(object sender, EventArgs e) => MessageBox.Show("Geo Average Enabled");
        private void btnDisGeoAvg_Click(object sender, EventArgs e) => MessageBox.Show("Geo Average Disabled");

        // ================== SMART TRACKER ==================
        private void btnTrackUp_Click(object sender, EventArgs e)
        {
             MainV2.comPort.doCommand(MAVLink.MAV_CMD.DO_DIGICAM_CONTROL, 6, 0, 0.1f, 0, 0,0,0,false);
        }
        private void btnTrackDown_Click(object sender, EventArgs e)
        {
           MainV2.comPort.doCommand(MAVLink.MAV_CMD.DO_DIGICAM_CONTROL, 6, 0, -0.1f, 0,0,0,0,false);
        }
        private void btnTrackLeft_Click(object sender, EventArgs e)
        {
            MainV2.comPort.doCommand(MAVLink.MAV_CMD.DO_DIGICAM_CONTROL, 6, 0.1f, 0, 0, 0,0,0,false);
        }
        private void btnTrackRight_Click(object sender, EventArgs e)
        {
            MainV2.comPort.doCommand(MAVLink.MAV_CMD.DO_DIGICAM_CONTROL, 6, -0.1f,0, 0, 0,0,0,false);
        }
        private void btnTrackCenter_Click(object sender, EventArgs e)
        {
            MainV2.comPort.doCommand((byte)MainV2.comPort.sysidcurrent, (byte)MainV2.comPort.compidcurrent,
                    MAVLink.MAV_CMD.DO_DIGICAM_CONTROL,0, 1, 0, 0, 0, 0,0);
        }

        // ================== EXTERNAL GPS ==================
        private void chkEnableGPS_CheckedChanged(object sender, EventArgs e)
        {
            if (chkEnableGPS.Checked)
                MessageBox.Show("External GPS Enabled");
            else
                MessageBox.Show("External GPS Disabled");
        }

        private void chkAccurateCrossing_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAccurateCrossing.Checked)
                MessageBox.Show("Accurate Ground Crossing Enabled");
            else
                MessageBox.Show("Accurate Ground Crossing Disabled");
        }

        private void btnGPSReset_Click(object sender, EventArgs e) => MessageBox.Show("GPS Reset Executed");

        private void InitializeJoystick()
        {
            joystickCenter = new System.Drawing.Point(
                (joystickPanel.Width - joystickKnob.Width) / 2,
                (joystickPanel.Height - joystickKnob.Height) / 2
            );

            joystickKnob.MouseDown += (s, e) => { joystickDragging = true; };
            joystickKnob.MouseUp += (s, e) => 
            { 
                joystickDragging = false;
                joystickKnob.Location = joystickCenter; // reset to center
            };

            joystickPanel.MouseMove += (s, e) =>
            {
                if (joystickDragging)
                {
                    int x = Math.Max(0, Math.Min(e.X - joystickKnob.Width / 2, joystickPanel.Width - joystickKnob.Width));
                    int y = Math.Max(0, Math.Min(e.Y - joystickKnob.Height / 2, joystickPanel.Height - joystickKnob.Height));
                    joystickKnob.Location = new Point(x, y);

                    // TODO: Map joystick X, Y to gimbal control values
                    Console.WriteLine($"Joystick X: {x}, Y: {y}");
                }
            };
        }

    }
}
