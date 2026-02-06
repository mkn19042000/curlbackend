using BRNetTAC;
using BRNetTAC.BRLib;
using BRNetTAC.ToolConfiguration;
using BRNetTAC.ToolConfiguration.Indusind;
using BRNETTACNET6.App_Code;
using BRNETTACNET6_INDUSIND.ToolConfiguration.Indusind;
using Jose;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;

namespace BRNETTACNET6.BRIntegratorApp.SMF_DEDUPE
{
    public partial class frmDeDupeGetCIF : Form
    {
        #region Declaration
        private string stage = "";
        private int TaskCount = 0;
        private int APIErrorCount = 0;
        private int TotalCountForDisplay = 0;
        System.Timers.Timer timer = new System.Timers.Timer();
        System.Windows.Forms.Timer timerStatus = new System.Windows.Forms.Timer();
        BRIntegratorTempConfig BrTempConfig = new BRIntegratorTempConfig();
        DeDupeCls DeDupeConfigKey = new DeDupeCls();
        BRIntegratorConfig BrConfig = new BRIntegratorConfig();
        ToolSecurityConfig Tls = new ToolSecurityConfig();
        Stopwatch stopwatch = new Stopwatch();
        WebConnector wc = new WebConnector();
        SQLClass DBConnect = new SQLClass();
        private delegate void label(object item);
        #endregion

        #region Globals
        //Region to Enable and Dis-able the close button in windows form

        internal const int SC_CLOSE = 0xF060;           //close button's code in windows api
        internal const int MF_GRAYED = 0x1;             //disabled button status (enabled = false)
        internal const int MF_ENABLED = 0x00000000;     //enabled button status
        internal const int MF_DISABLED = 0x00000002;    //disabled button status

        [DllImport("user32.dll")] //Importing user32.dll for calling required function
        private static extern IntPtr GetSystemMenu(IntPtr HWNDValue, bool Revert);

        /// HWND: An IntPtr typed handler of the related form
        /// It is used from the Win API "user32.dll"

        [DllImport("user32.dll")] //Importing user32.dll for calling required function again
        private static extern int EnableMenuItem(IntPtr tMenu, int targetItem, int targetStatus);
        public class MemoryManagement
        {
            [DllImportAttribute("kernel32.dll", EntryPoint = "SetProcessWorkingSetSize", ExactSpelling = true, CharSet =
            CharSet.Ansi, SetLastError = true)]

            private static extern int SetProcessWorkingSetSize(IntPtr process, int minimumWorkingSetSize, int
            maximumWorkingSetSize);

            public static void FlushMemory()
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                if (Environment.OSVersion.Platform == PlatformID.Win32NT)
                {
                    SetProcessWorkingSetSize(System.Diagnostics.Process.GetCurrentProcess().Handle, -1, -1);
                }
            }
        }
        #endregion

        #region New Global Variables and functions Added		
        private void Form1_Paint(object? sender, PaintEventArgs e)
        {
            // Create a Graphics object for custom drawing
            Graphics g = e.Graphics;

            // Define the border color
            Pen borderColorPen = new Pen(Color.Red, 3); // You can change the color and thickness as needed

            // Draw a rectangle with the specified border color around the form
            g.DrawRectangle(borderColorPen, 0, 0, this.Width - 1, this.Height - 1);
        }
        private void AppendText(string text, Color color)
        {
            try
            {
                if (rtbApplicationStatus.InvokeRequired)
                {
                    rtbApplicationStatus.Invoke(new Action(() => AppendText(text, color)));
                }
                else
                {
                    rtbApplicationStatus.SelectionColor = color;
                    rtbApplicationStatus.AppendText(text + " ... " + DateTime.Now.ToString() + "\n");
                    rtbApplicationStatus.SelectionColor = rtbApplicationStatus.ForeColor; // Reset the text color
                    rtbApplicationStatus.ScrollToCaret();
                }
            }
            catch (Exception)
            {
                //MessageBox.Show(exx.Message.ToString());
            }
        }
        private void ClearSpecificLines(int numberOfLinesToClear)
        {
            try
            {
                if (rtbApplicationStatus.Lines.Length >= numberOfLinesToClear)
                {
                    // Remove the first 'n' lines
                    rtbApplicationStatus.Lines = rtbApplicationStatus.Lines.Skip(numberOfLinesToClear).ToArray();
                }
                else
                {
                    // If there are fewer lines than you want to clear, simply clear the entire richTextBox1
                    rtbApplicationStatus.Clear();
                }
            }
            catch (Exception)
            {
                //MessageBox.Show("Clear Text Method - " + exx.Message.ToString());
            }
        }
        private void AddTimerStatusLabel(object item)
        {
            try
            {
                if (this.lblTimerStatus.InvokeRequired)
                {
                    // This is a worker thread so delegate the task.
                    this.lblTimerStatus.MaximumSize = new Size(400, 30);
                    this.lblTimerStatus.ForeColor = item.ToString() == "E" ? Color.FromArgb(0, 192, 0) : Color.Red;
                    this.lblTimerStatus.Invoke(new label(this.AddLabel), item);
                }
                else
                {
                    // This is the UI thread so perform the task.
                    this.lblTimerStatus.MaximumSize = new Size(400, 50);
                    this.lblTimerStatus.ForeColor = item.ToString() == "E" ? Color.FromArgb(0, 192, 0) : Color.Red;
                    this.lblTimerStatus.Text = item.ToString();
                }
                if (this.pictureBox1.InvokeRequired)
                {
                    pictureBox1.Invoke(() =>
                    {
                        this.pictureBox1.BackgroundImage = item.ToString() == "E" ? Bitmap.FromFile(AppDomain.CurrentDomain.BaseDirectory + "ClockGreen.png") : Bitmap.FromFile(AppDomain.CurrentDomain.BaseDirectory + "ClockRed.png");
                    });
                    // This is a worker thread so delegate the task.                   
                }
                else
                {
                    //This is the UI thread so perform the task.
                    if (item.ToString() == "E")
                    {
                        byte[] imageBytes = System.IO.File.ReadAllBytes((AppDomain.CurrentDomain.BaseDirectory + "ClockGreen_65x65.png"));
                        using (MemoryStream ms = new MemoryStream(imageBytes))
                        {
                            Image decodedImage = Image.FromStream(ms);
                            pictureBox1.Image = decodedImage;
                        }
                        //pictureBox1.Image = Image.FromFile(AppDomain.CurrentDomain.BaseDirectory + "ClockGreen.png");
                    }
                    else
                    {
                        byte[] imageBytes = System.IO.File.ReadAllBytes((AppDomain.CurrentDomain.BaseDirectory + "ClockRed_65x65.png"));
                        using (MemoryStream ms = new MemoryStream(imageBytes))
                        {
                            Image decodedImage = Image.FromStream(ms);
                            pictureBox1.Image = decodedImage;
                        }
                    }
                }
            }
            catch (Exception)
            {

            }
        }
        private void AddAPIToolLabel(object item)
        {
            try
            {
                if (this.lblAPICurrentStatus.InvokeRequired)
                {
                    // This is a worker thread so delegate the task.
                    this.lblAPICurrentStatus.MaximumSize = new Size(400, 30);
                    this.lblAPICurrentStatus.Invoke(new label(this.AddLabel), item);
                }
                else
                {
                    // This is the UI thread so perform the task.
                    this.lblAPICurrentStatus.MaximumSize = new Size(400, 30);
                    this.lblAPICurrentStatus.Text = item.ToString();
                }
            }
            catch (Exception)
            {

            }
        }
        private void AddStopWatchToolLabel(object item)
        {
            try
            {
                if (this.lblBatchStatus.InvokeRequired)
                {
                    // This is a worker thread so delegate the task.
                    this.lblBatchStatus.MaximumSize = new Size(400, 30);
                    this.lblBatchStatus.Invoke(new label(this.AddLabel), item);
                }
                else
                {
                    // This is the UI thread so perform the task.
                    this.lblBatchStatus.MaximumSize = new Size(400, 30);
                    this.lblBatchStatus.Text = item.ToString();
                }
            }
            catch (Exception)
            {

            }
        }
        private void AddToolLabel(object item)
        {
            try
            {
                if (this.lblToolStatusDesc.InvokeRequired)
                {
                    // This is a worker thread so delegate the task.
                    this.lblToolStatusDesc.MaximumSize = new Size(400, 30);

                    switch (item.ToString())
                    {
                        case "Stopped":
                            this.lblToolStatusDesc.ForeColor = Color.Red;
                            break;
                        case "Stopping, Please wait...":
                            this.lblToolStatusDesc.ForeColor = Color.DarkOrange;
                            break;
                        case "Stopping":
                            this.lblToolStatusDesc.ForeColor = Color.DarkOrange;
                            break;
                        case "Started":
                            this.lblToolStatusDesc.ForeColor = Color.Green;
                            break;
                        default:
                            this.lblToolStatusDesc.ForeColor = Color.Black;
                            break;
                    }
                    this.lblToolStatusDesc.Invoke(new label(this.AddLabel), item);
                }
                else
                {
                    // This is the UI thread so perform the task.
                    this.lblToolStatusDesc.MaximumSize = new Size(400, 30);
                    switch (item.ToString())
                    {
                        case "Stopped":
                            this.lblToolStatusDesc.ForeColor = Color.Red;
                            break;
                        case "Stopping, Please wait...":
                            this.lblToolStatusDesc.ForeColor = Color.DarkOrange;
                            break;
                        case "Stopping":
                            this.lblToolStatusDesc.ForeColor = Color.DarkOrange;
                            break;
                        case "Started":
                            this.lblToolStatusDesc.ForeColor = Color.Green;
                            break;
                        default:
                            this.lblToolStatusDesc.ForeColor = Color.Black;
                            break;
                    }
                    this.lblToolStatusDesc.Text = item.ToString();
                }
            }
            catch (Exception)
            {

            }
        }
        private void AddThreadCountToolLabel(object item)
        {
            try
            {
                if (this.lblThreadCount.InvokeRequired)
                {
                    // This is a worker thread so delegate the task.
                    this.lblThreadCount.MaximumSize = new Size(400, 30);
                    this.lblThreadCount.Invoke(new label(this.AddLabel), item);
                }
                else
                {
                    // This is the UI thread so perform the task.
                    this.lblThreadCount.MaximumSize = new Size(400, 30);
                    this.lblThreadCount.Text = item.ToString();
                }
            }
            catch (Exception)
            {

            }
        }

        private void AddLabel(object item)
        {
            try
            {
                if (this.lblCurrentStatusDesc.InvokeRequired)
                {
                    this.lblCurrentStatusDesc.MaximumSize = new Size(400, 30);
                    this.lblCurrentStatusDesc.Invoke(new label(this.AddLabel), item);
                }
                else
                {
                    this.lblCurrentStatusDesc.MaximumSize = new Size(400, 50);
                    this.lblCurrentStatusDesc.Text = item.ToString();
                }
            }
            catch (Exception)
            {

            }
        }

        private void AddAPIPendingCountToolLabel(object item)
        {
            try
            {
                if (this.lblPendingCount.InvokeRequired)
                {
                    // This is a worker thread so delegate the task.
                    this.lblPendingCount.MaximumSize = new Size(400, 30);
                    this.lblPendingCount.Invoke(new label(this.AddLabel), item);
                }
                else
                {
                    // This is the UI thread so perform the task.
                    this.lblPendingCount.MaximumSize = new Size(400, 30);
                    this.lblPendingCount.Text = item.ToString();
                }
            }
            catch (Exception)
            {

            }
        }
        #endregion New Global Variables and functions Added

        public frmDeDupeGetCIF()
        {
            InitializeComponent();
        }

        public frmDeDupeGetCIF(BRIntegratorConfig BRI)
        {
            InitializeComponent();

            #region Newly Added
            ToolTip toolTip1 = new ToolTip();
            toolTip1.SetToolTip(btnCopy, "Click Here to Copy the Text");
            toolTip1.SetToolTip(btnStart, "Click Here to Start the Application");

            rtbApplicationStatus.BackColor = Color.Black;
            rtbApplicationStatus.ForeColor = Color.White;
            rtbApplicationStatus.Font = new Font("Consolas", 12);
            rtbApplicationStatus.ReadOnly = true;
            AppendText("Application Is Ready to Start!", Color.White);

            this.Paint += Form1_Paint;

            if (!timer.Enabled)
                StartForm.GETCIFToolStatus = "Not Started";
            #endregion

            timerStatus.Tick += timerStatusClick_Tick;
            timerStatus.Interval = 250;
            timerStatus.Start();

            TimeSpan tsp = TimeSpan.FromMinutes(Convert.ToInt32(ConfigurationManager.AppSettings["TimerInterval"]));
            double intervalMs = tsp.TotalMilliseconds - 57000;
            timer.Interval = intervalMs > 0 ? intervalMs : 1000;
            timer.Elapsed += timerClick_Tick;
            timer.AutoReset = true;

            string ConString = ConfigurationManager.AppSettings[BRI.ConKey] ?? string.Empty;
            try
            {
                ConString = Tls.Decrypt(ConString);
            }
            catch (Exception ex)
            {
                AppendText("[ERROR] Connection decryption failed: " + ex.Message, Color.Red);
            }

            BrTempConfig.BankID = BRI.BankID;
            BrTempConfig.EventID = BRI.EventID;
            BrTempConfig.EventName = BRI.EventName;
            BrTempConfig.URL = BRI.URL;
            BrTempConfig.ThreadCount = BRI.ThreadCount;
            BrTempConfig.ConKey = ConString;
            BrTempConfig.Type = BRI.Type;

            BrConfig = new BRIntegratorConfig
            {
                BankID = BrTempConfig.BankID,
                EventID = BrTempConfig.EventID,
                EventName = BrTempConfig.EventName,
                URL = BrTempConfig.URL,
                ThreadCount = BrTempConfig.ThreadCount,
                ConKey = BrTempConfig.ConKey,
                Type = BrTempConfig.Type
            };

            btnStop.Enabled = false;

            if (BrConfig.Type == "A")
            {
                timer.Enabled = true;
                btnStart.Enabled = false;

                StartForm.GETCIFToolStatus = BRI.EventName + " Application Running..";
                StartForm.GETCIFDDFlag = "Started";
                StartForm.GETCIFStarting = true;
                StartForm.GETCIFStopping = false;

                try
                {
                    btn_start_Click(BrConfig);
                }
                catch (Exception ex)
                {
                    AppendText("[FATAL ERROR] During Start: " + ex.Message, Color.Red);
                    SafeStopTimer();
                }

                btnStart.Enabled = false;
                btnStop.Enabled = true;
                CloseButton.EnableDisable(this, false);
            }

            if (!timer.Enabled)
                AppendText("Please Click Start Button to Initiate!", Color.White);
        }

        private void SafeStartTimer()
        {
            try
            {
                if (timer != null && !timer.Enabled)
                {
                    //timer.Interval = 1000;
                    timer.Start();
                    timer.Enabled = true;
                }
            }
            catch (ObjectDisposedException ex)
            {
                ErrorLog.CommanLogForALLForm("GETCIF", "Exception", "EX1013", "SafeStartTimer", "Timer disposed when starting: " + ex, "", "", "", "", "", "", "", "", "true");
            }
        }

        private void SafeStopTimer()
        {
            try
            {
                if (timer != null && timer.Enabled)
                {
                    timer.Stop();
                    timer.Enabled = false;
                }
            }
            catch (ObjectDisposedException ex)
            {
                ErrorLog.CommanLogForALLForm("GETCIF", "Exception", "EX1014", "SafeStopTimer", "Timer disposed when stopping: " + ex, "", "", "", "", "", "", "", "", "true");
            }
        }

        private void timerStatusClick_Tick(object? sender, EventArgs e)
        {
            try
            {
                timerStatus.Stop();

                AddTimerStatusLabel(timer.Enabled ? "Enabled" : "Disabled");
                AddLabel(StartForm.GETCIFCurrentStatus ?? "No Status");
                AddToolLabel(StartForm.GETCIFToolStatus ?? "Tool Not Started");
                AddAPIToolLabel(StartForm.GETCIFAPICurrentStatus ?? "No API Status");

                string elapsedSec = stopwatch?.Elapsed.TotalSeconds > 0
                    ? $"{(int)stopwatch.Elapsed.TotalSeconds}(Secs)"
                    : "0(Secs)";
                AddStopWatchToolLabel($"{TotalCountForDisplay}(Count) / {elapsedSec}");

                AddThreadCountToolLabel($"{StartForm.GETCIFThreadCount}/{Environment.ProcessorCount}(Max)");
                AddAPIPendingCountToolLabel(StartForm.GETCIFAPIPendingCount.ToString());

                switch ((StartForm.GETCIFDDFlag ?? string.Empty).ToLower())
                {
                    case "started":
                        btnStart.Enabled = false;
                        btnStop.Enabled = true;
                        CloseButton.EnableDisable(this, false);
                        break;

                    case "stopped":
                        btnStop.Enabled = false;
                        btnStart.Enabled = true;
                        CloseButton.EnableDisable(this, true);
                        break;

                    case "stopping":
                        btnStop.Enabled = false;
                        btnStart.Enabled = false;
                        CloseButton.EnableDisable(this, false);
                        break;
                }
            }
            catch (Exception ex)
            {
                AppendText("[timerStatusClick_Tick ERROR] " + ex.ToString(), Color.Red);
            }
            finally
            {
                timerStatus.Start();
            }
        }

        private void btn_start_Click(BRIntegratorConfig Config)
        {
            try
            {
                timer_Tick();
            }
            catch (Exception ex)
            {
                ErrorLog.CommanLogForALLForm("GETCIF", "Exception", "EX001", "btn_start_Click", ex.Message, "", "", "", "", "", "", "", "", "true");
                AppendText("[btn_start_Click ERROR] " + ex.Message, Color.Red);
                btnStop.Enabled = false;
                btnStart.Enabled = true;
                CloseButton.EnableDisable(this, true);
            }
        }

        private void timerClick_Tick(object? sender, EventArgs e)
        {
            try
            {
                int numberOfLinesToClear = 1000;

                if (rtbApplicationStatus.InvokeRequired)
                {
                    rtbApplicationStatus.Invoke(new Action(() =>
                    {
                        try
                        {
                            ClearSpecificLines(numberOfLinesToClear);
                        }
                        catch (Exception ex)
                        {
                            AppendText("[ClearSpecificLines ERROR] " + ex.Message, Color.Red);
                        }
                    }));
                }
                else
                {
                    try
                    {
                        ClearSpecificLines(numberOfLinesToClear);
                    }
                    catch (Exception ex)
                    {
                        AppendText("[ClearSpecificLines ERROR] " + ex.Message, Color.Red);
                    }
                }

                timer_Tick();
            }
            catch (Exception ex)
            {
                StartForm.GETCIFCurrentStatus = "timerClick_Tick : " + ex.Message;
                ErrorLog.CommanLogForALLForm("GETCIF", "Exception", "EX103", "", ex.Message, "", "", "", "", "", "", "", "", "true");
            }
        }

        private async void timer_Tick()
        {
            BRIntegratorConfig? BrTac = null;
            DataSet? dsToolDet = null;

            try
            {
                SafeStopTimer();

                BrTac = BrTempConfig != null ? new BRIntegratorConfig
                {
                    EventID = BrTempConfig.EventID ?? "",
                    EventName = BrTempConfig.EventName ?? "",
                    URL = BrTempConfig.URL ?? "",
                    ThreadCount = BrTempConfig.ThreadCount ?? "5",
                    ConKey = BrTempConfig.ConKey ?? "",
                    Type = BrTempConfig.Type ?? "M"
                } : throw new NullReferenceException("BrTempConfig is null");

                bool startapp = false;
                SqlParameter[]? BRResParam = null;

                if (StartForm.IsMultiToolRequired)
                {
                    BRResParam = new SqlParameter[2];
                    BRResParam[0] = new SqlParameter("@BankID", string.IsNullOrEmpty(StartForm.BankID) ? DBNull.Value : StartForm.BankID);
                    BRResParam[1] = new SqlParameter("@ToolID", string.IsNullOrEmpty(StartForm.ToolID) ? DBNull.Value : StartForm.ToolID);
                }
                else
                {
                    BRResParam = new SqlParameter[1];
                    BRResParam[0] = new SqlParameter("@BankID", string.IsNullOrEmpty(StartForm.BankID) ? DBNull.Value : StartForm.BankID);
                }

                dsToolDet = StartForm.IsMultiToolRequired
                    ? DBConnect.ExecuteBRTACSP_Return("p_IntegratorConfig_Tool", BRResParam, StartForm.TACConString)
                    : DBConnect.ExecuteBRTACSP_Return("p_IntegratorConfig", BRResParam, StartForm.TACConString);

                string ConString = "";

                if (dsToolDet?.Tables.Count > 0 && dsToolDet.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow row in dsToolDet.Tables[0].Rows)
                    {
                        string eventId = row["EventID"]?.ToString()?.ToUpper() ?? "";
                        string eventType = row["EventType"]?.ToString() ?? "";

                        if (eventId == "GETCIF" && (eventType == "A" || (eventType == "M" && BrTac.Type == "M")))
                        {
                            startapp = true;
                            BrTac.BankID = row["BankID"]?.ToString() ?? "";
                            BrTac.EventID = row["EventID"]?.ToString() ?? "";
                            BrTac.EventName = row["EventName"]?.ToString() ?? "";
                            BrTac.URL = row["URL"]?.ToString() ?? "";

                            if (dsToolDet.Tables.Count > 1 && dsToolDet.Tables[1].Rows.Count > 0 && dsToolDet.Tables[1].Columns.Contains("BankName"))
                                BrTac.BankName = dsToolDet.Tables[1].Rows[0]["BankName"].ToString() ?? "";
                            else
                                BrTac.BankName = "Unknown BankName";

                            BrTac.ThreadCount = row["ThreadCount"]?.ToString() ?? "5";
                            BrTac.IsStopProcessData = (row["IsStopProcessData"] != DBNull.Value && row["IsStopProcessData"] != null) ? Convert.ToBoolean(row["IsStopProcessData"]) : false;
                            BrTac.IsLogRequired = (row["IsLogRequired"] != DBNull.Value && row["IsLogRequired"] != null) ? Convert.ToBoolean(row["IsLogRequired"]) : false;
                            BrTac.IsAPILogRequired = (row["IsAPILogRequired"] != DBNull.Value && row["IsAPILogRequired"] != null) ? Convert.ToBoolean(row["IsAPILogRequired"]) : false;
                            BrTac.APITimeOut = Convert.ToInt16(row["APITimeOutInSeconds"]);

                            string conKeyName = row["ConnectionKey"]?.ToString() ?? "";
                            if (!string.IsNullOrEmpty(conKeyName))
                            {
                                ConString = ConfigurationManager.AppSettings[conKeyName] ?? "";
                                if (!string.IsNullOrEmpty(ConString))
                                {
                                    try
                                    {
                                        ConString = Tls.Decrypt(ConString);
                                    }
                                    catch (Exception ex)
                                    {
                                        ErrorLog.CommanLogForALLForm("GETCIF", "Exception", "1013", "timer_Tick", ex.Message.ToString(), "", "", "", "", "", "", "", "", "true");
                                    }
                                    BrTac.ConKey = ConString;
                                }
                            }

                            if (BrTac.IsStopProcessData)
                            {
                                AppendText("Request Received From BackEnd Not To Process Data, No Process Will be Taken Care", Color.Red);
                                startapp = false;
                            }
                            else
                            {
                                await SplitThread(BrTac);
                            }

                            break;
                        }
                    }

                    if (!startapp)
                    {
                        // Log reason for not starting even though config data was found
                        ErrorLog.CommanLogForALLForm("GETCIF", "NoData", "104", "", "Not running", "", "", "", "", "", "", "", "", "true");
                        stage = "";
                    }
                }
                else
                {
                    // Log when no config data was found at all
                    ErrorLog.CommanLogForALLForm("GETCIF", "NoData", "ERR002", stage, "Not running", "", "", "", "", "", "", "", "", "true");
                    stage = "";
                }
            }
            catch (Exception ex)
            {
                ErrorLog.CommanLogForALLForm("GETCIF", "Exception", "106", stage + " timer_Tick", ex.Message, "", "", "", "", "", "", "", "", "true");
                stage = "";
            }
            finally
            {
                dsToolDet = null;
                if (StartForm.GETCIFStarting && !StartForm.GETCIFStopping)
                {
                    SafeStartTimer();
                }
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            DeDupeCls? Config = null;
            try
            {
                AppendText("Getting Config Values", Color.DarkOrange);
                btnConfiguration.Enabled = false;
                Config = getDeDupeConfig(BrConfig);
                AppendText("Reading Config Values", Color.DarkOrange);
                DeDupeConfigKey.Region = Config?.Region;
                DeDupeConfigKey.IshttpsRequired = Config?.IshttpsRequired;
                DeDupeConfigKey.IsSSLRequired = Config?.IsSSLRequired;
                DeDupeConfigKey.IsLogRequired = string.IsNullOrEmpty(Config?.IsLogRequired) ? "false" : Config.IsLogRequired;
                DeDupeConfigKey.IsAPILogRequired = string.IsNullOrEmpty(Config?.IsAPILogRequired) ? "false" : Config.IsAPILogRequired;

                StartForm.GETCIFToolStatus = BrConfig.EventName + " Application Running..";
                StartForm.GETCIFDDFlag = "Started";
                StartForm.GETCIFStarting = true;
                StartForm.GETCIFStopping = false;

                btn_start_Click(BrConfig);

                AppendText("Application Started", Color.Blue);
                btnStart.Enabled = false;
                btnStop.Enabled = true;
                CloseButton.EnableDisable(this, false);
            }
            catch (Exception ex)
            {
                StartForm.GETCIFToolStatus = ex.Message;
                AppendText("Exception Occurred: " + ex.Message, Color.Red);
            }
        }

        private void btnStop_Click(object? sender, EventArgs? e)
        {
            try
            {
                StartForm.GETCIFStarting = false;
                StartForm.GETCIFStopping = true;

                AppendText("As per the Request, Application Has Been Stopped. No Records Will Be Processed.", Color.Red);
                StartForm.GETCIFDDFlag = "Stopped";
                StartForm.GETCIFToolStatus = "Stopped";
                StartForm.GETCIFAPICurrentStatus = "";

                stopwatch.Stop();
                stopwatch.Reset();

                SafeStopTimer();

                btnStart.Enabled = true;
                btnStop.Enabled = false;
                btnConfiguration.Enabled = true;

                StartForm.GETCIFCurrentStatus = "";
                CloseButton.EnableDisable(this, true);
            }
            catch (Exception ex)
            {
                StartForm.GETCIFToolStatus = ex.Message;
                btnStart.Enabled = true;
                SafeStopTimer();
            }
        }

        private async Task SplitThread(BRIntegratorConfig Config)
        {
            DataSet? DS_GETSP = new DataSet();
            string strRequestStatusID = "";
            string RegionID = "";
            string DedupeSPName = "";
            try
            {
                stage = "Calling the procedure retrieving the record";
                StartForm.GETCIFCurrentStatus = stage;
                strRequestStatusID = "ADDREQ";
                RegionID = DeDupeConfigKey.Region;
                try
                {
                    DedupeSPName = ConfigurationManager.AppSettings["DedupeSPName"].ToString();
                }
                catch (Exception ex)
                {
                    StartForm.SMF_DEDUPCurrentStatus = "DedupeSPName key is missing or has an empty value in app.config." + ex.Message.ToString();
                    ErrorLog.CommanLogForALLForm("GETCIF", "Exception", "190", stage, "DedupeSPName key is missing or has an empty value in app.config.", "", "", "", "", "", "", "", "", "true");
                }
                try
                {
                    SqlParameter[]? BrReqparam = new SqlParameter[2];
                    BrReqparam[0] = new SqlParameter("@RegionID", RegionID == "" || RegionID == null ? System.Convert.DBNull : RegionID);
                    BrReqparam[1] = new SqlParameter("@RequestStatusID", strRequestStatusID == "" || strRequestStatusID == null ? System.Convert.DBNull : strRequestStatusID);
                    StartForm.GETCIFCurrentStatus = "Calling SP to Fetch Records...";
                    AppendText("SP Calling is Happening!", Color.Yellow);
                    DS_GETSP = DBConnect.ExecuteBR_Return(DedupeSPName, BrReqparam, Config.ConKey);
                    AppendText("SP Calling is Completed!", Color.Yellow);
                }
                catch (Exception ex)
                {
                    StartForm.GETCIFCurrentStatus = ex.Message.ToString();
                    ErrorLog.CommanLogForALLForm("GETCIF", "Exception", "185", stage, "Calling the procedure:" + ex.Message.ToString(), "", "", "", "", "", "", "", "", "true");
                }
                TotalCountForDisplay = 0;
                if (DS_GETSP?.Tables.Count > 0 && DS_GETSP.Tables[0].Rows.Count > 0)
                {
                    int recordCount = DS_GETSP.Tables[0].Rows.Count;
                    TotalCountForDisplay = recordCount;

                    stage = "Processing records";
                    AppendText($"SP Returned {recordCount} Records!", Color.DarkOrange);

                    await Parallel_Loop(DS_GETSP, Config);

                    MemoryManagement.FlushMemory();
                    StartForm.GETCIFDDStatus = true;

                    StartForm.GETCIFToolStatus = Config.EventName + " Application Running..";
                    StartForm.GETCIFCurrentStatus = "Waiting for the next queue";
                }
                else
                {
                    StartForm.GETCIFCurrentStatus = "No Data to process";
                    AppendText("SP Did Not Return Any Data!", Color.Yellow);
                    ErrorLog.CommanLogForALLForm("GETCIF", "NoData", "110", stage, "No Data To Request", "", "", "", "", "", "", "", "", "true");
                }
            }
            catch (Exception ex)
            {
                StartForm.GETCIFCurrentStatus = ex.Message;
                AppendText("SplitThread Exception: " + ex.Message, Color.Red);
                ErrorLog.CommanLogForALLForm("GETCIF", "Exception", "155", stage, ex.Message, "", "", "", "", "", "", "", "", "true");
            }
            finally
            {
                TaskCount = 0;
                DS_GETSP = null;
                stage = "";
            }
        }

        public async Task Parallel_Loop(DataSet dtRequest, BRIntegratorConfig Config)
        {
            try
            {
                TaskCount = 0;
                APIErrorCount = 0;
                stage = "Thread Creation";
                int d = dtRequest.Tables[0].Rows.Count;

                #region Header Info Update
                DateTime batchStartTime = DateTime.Now;

                if (dtRequest.Tables[0].Columns.Contains("TotalPendingCount"))
                {
                    StartForm.GETCIFAPIPendingCount = dtRequest.Tables[0].Rows[0]["TotalPendingCount"]?.ToString() ?? "";
                }
                StartForm.GETCIFThreadCount = Config.ThreadCount;
                StartForm.GETCIFCurrentStatus = "Data Processing... Tasks Started";
                StartForm.GETCIFBatchStatus = "Current Batch Started Time : " + batchStartTime.ToString();
                #endregion

                #region Newly Added parallel to WhenAll
                var tasks = new List<Task<bool>>();
                foreach (DataRow Odr in dtRequest.Tables[0].Rows)
                {
                    int index = dtRequest.Tables[0].Rows.IndexOf(Odr);
                    var task = Task.Run(() => GetRequestDetails(Odr, dtRequest, Config, index, d));
                    tasks.Add(task);
                }
                try
                {
                    try
                    {
                        StartForm.GETCIFCurrentStatus = "Data Processing... Tasks Started";
                    }
                    catch (Exception ex)
                    {
                        AppendText(ex.Message, Color.Red);
                    }
                    stopwatch.Reset();
                    stopwatch.Start();
                    var results = await Task.WhenAll(tasks);
                    if (results.Any(r => !r))
                    {
                        ErrorLog.CommanLogForALLForm(Config.EventID, "Exception", "1025", stage, "Error in perticular task", "", "", "", "", "", "", "", "", "true");
                    }
                    stopwatch.Stop();
                }
                catch (Exception ex)
                {
                    AppendText(ex.Message, Color.Red);
                }
                #endregion

                #region Footer Info Update
                TimeSpan timeTaken = DateTime.Now - batchStartTime;

                StartForm.GETCIFCurrentStatus = $"Data Process Completed: {TaskCount}/{d}";
                StartForm.GETCIFAPICurrentStatus = $"API Error: {APIErrorCount}/{d}";
                StartForm.GETCIFBatchStatus = $"Completed in {timeTaken.TotalSeconds:F2} seconds";
                #endregion
            }
            catch (Exception ex)
            {
                StartForm.GETCIFCurrentStatus = ex.Message;
                ErrorLog.CommanLogForALLForm("GETCIF", "Exception", "542", "Parallel_Loop " + stage, ex.Message, BrConfig.URL ?? "", "", "", "", "", "", "", "", "true");
            }
        }

        public bool GetRequestDetails(DataRow drData, DataSet RequestDS, BRIntegratorConfig Config, int index, int Tot_Count)
        {
            string strDDRefNo = "";
            string strDeDupeReqXML = "";
            string strAadharNumber = "";
            string RequestTypeID = "";
            string strPincode1 = "";
            string strPincode2 = "";
            string strPincode3 = "";
            string ResponseDT = "";
            string strRequestDT = "";
            string strResponse = "";
            string strResponsexml = "";
            string strMsg = "";
            string Err = "";
            XmlDocument Response = null;
            string json = "";
            string strPincode1res = "";
            string strPincode2res = "";
            string strPincode3res = "";
            string[] URL = null;
            string URLGETCIF = "";
            string URLPincode = "";
            string strLogFileName = "";
            string strErrorResponse = "";
            string AadhaarNumber = "";
            string AADNO = "";
            string m = "";
            bool IsValid = true;
            XmlDocument doc = new XmlDocument();
            WebConnector wc1 = null;

            try
            {   
                #region Newly Added - Initialize Reference Number
                try
                {
                    strDDRefNo = drData["DDRefNo"].ToString() ?? "DDRefNo is Empty";
                    RequestTypeID = drData["RequestTypeID"].ToString();
                    strDeDupeReqXML = drData["InputXML"].ToString();
                    strAadharNumber = drData["AadharNumber"].ToString();
                    strPincode1 = drData["Pincode1"].ToString();
                    strPincode2 = drData["Pincode2"].ToString();
                    strPincode3 = drData["Pincode3"].ToString();
                    strLogFileName = strDDRefNo + "_" + index + "_" + System.DateTime.Now.ToString("_ss_fff") + "_" + DateTime.Now.ToFileTime().ToString() + "_" + TaskCount.ToString();

                    ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2001", "Entered in GetRequestDetails Method and Extracting data from DataRow","", "", "", "", "", "", "", "","", DeDupeConfigKey.IsLogRequired ?? "false");
                    try
                    {
                        StartForm.GETCIFCurrentStatus = "Data Processing... - " + TaskCount + "/" + Tot_Count + " - " + strDDRefNo;
                    }
                    catch (Exception ex)
                    {
                        StartForm.GETCIFCurrentStatus = ex.Message;
                    }
                }
                catch (Exception ex)
                {
                    ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2003", "DATA EXTRACTION FAILED", $"Error: {ex.Message}", "", "", "", "", "", "", "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                    throw;
                }
                #endregion  

                #region Getting API Details
                AppendText("Getting API Details..." + strDDRefNo + "!", Color.Orange);
                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2004", "API URL Parsing Start", "", Config.URL, "", "", "", "", "", "", "", DeDupeConfigKey.IsLogRequired ?? "false");

                try
                {
                    URL = Config.URL.Split(';');
                    URLGETCIF = URL[0];
                    URLPincode = URL[1];
                    ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2005", "API URL Details Retrieved Successfully", "", "", "", "", "", "", "", "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                }
                catch (Exception ex)
                {
                    IsValid = false;
                    Err = "URL Parsing Error: " + ex.Message;
                    ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2006", "API URL Parsing Failed", Err, "", "", "", "", "", "", "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                }
                #endregion
                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2007", "Pincode API Call Happening", Err, URLPincode, "", "", "", "", "", "", "", DeDupeConfigKey.IsLogRequired ?? "false");

                #region Get City, District, State From Search Pincode API
                AppendText("Get Pincode Details..." + strDDRefNo + "!", Color.Orange);

                if (IsValid)
                {
                    #region Pincode1 Processing
                    try
                    {
                        if (!string.IsNullOrEmpty(strPincode1))
                        {
                            AppendText("Processing Pincode1..." + strDDRefNo + "!", Color.Yellow);
                            ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2008", "Calling API for Pincode1", Err, URLPincode, "", strPincode1, "", "", "", "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                            try
                            {
                                strPincode1res = wc.WebReqGetPinCodeDetails(strPincode1.ToString(), RequestDS, URLPincode);
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2009", "PINCODE1 API RESPONSE", Err, URLPincode, "", strPincode1, "", strPincode1res, "", "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                XmlDocument ResponseXML = null;

                                try
                                {
                                    ResponseXML = JsonConvert.DeserializeXmlNode(strPincode1res);
                                }
                                catch (Exception er)
                                {
                                    ResponseXML = JsonConvert.DeserializeXmlNode(strPincode1res, "Data");
                                }
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2010", "PINCODE1 Response XML Conversion", Err, URLPincode, "", strPincode1, "", strPincode1res, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                DataSet ds = new DataSet();
                                ds = ConvertXMLToDataSet(ResponseXML.InnerXml.ToString());
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2011", "PINCODE1 DATASET", Err, URLPincode, "", strPincode1, "", strPincode1res, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                string City = "";
                                string District = "";
                                string State = "";

                                if (ds != null && ds.Tables.Count > 0)
                                {
                                    for (int i = 0; i < ds.Tables.Count; i++)
                                    {
                                        if (ds.Tables[i].Rows.Count > 0 && ds.Tables[i].TableName.ToString() == "ResponseData")
                                        {
                                            City = ds.Tables[i].Rows[0]["City"].ToString();
                                            District = ds.Tables[i].Rows[0]["District"].ToString();
                                            State = ds.Tables[i].Rows[0]["StateCode"].ToString();
                                            ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2012", "PINCODE1 DATA EXTRACTED",Err, URLPincode, "", strPincode1, "", strPincode1res, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                            break;
                                        }
                                    }
                                }
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2013", "PINCODE1 XML REPLACEMENT", Err, URLPincode, "", strPincode1, "", strPincode1res, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                strDeDupeReqXML = strDeDupeReqXML.Replace("~City1", City);
                                strDeDupeReqXML = strDeDupeReqXML.Replace("~District1", District);
                                strDeDupeReqXML = strDeDupeReqXML.Replace("~State1", State);
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2014", "Pincode1 Processing Completed", Err, URLPincode, "", strPincode1, "", strPincode1res, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                            }
                            catch (Exception ex)
                            {
                                IsValid = false;
                                Err = Err + " Get Pincode1 Details API Error: " + ex.Message.ToString() + " - Pincode1 - " + strPincode1;
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2015", "Pincode1 Processing Failed", Err, URLPincode, "", strPincode1, "", strPincode1res, "", "", "", "true");
                            }
                        }
                        else
                        {
                            strDeDupeReqXML = strDeDupeReqXML.Replace("~City1", "");
                            strDeDupeReqXML = strDeDupeReqXML.Replace("~District1", "");
                            strDeDupeReqXML = strDeDupeReqXML.Replace("~State1", "");
                            ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2016", "PINCODE1 SKIPPED", "Pincode1 is empty - placeholders replaced with empty strings", URLPincode, "", strPincode1, "", strPincode1res, "", "", "", "true");
                        }
                    }
                    catch (Exception ex)
                    {
                        IsValid = false;
                        Err = Err + " Pincode1 Processing Exception: " + ex.Message;
                        ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2017", "Pincode1 Exception", Err, URLPincode, "", strPincode1, "", strPincode1res, "", "", "", "true");
                    }
                    #endregion

                    #region Pincode2 Processing
                    try
                    {
                        if (!string.IsNullOrEmpty(strPincode2))
                        {
                            AppendText("Processing Pincode2..." + strDDRefNo + "!", Color.Yellow);
                            ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2018", "Calling API for Pincode2", Err, URLPincode, "", strPincode1, "", "", "", "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                            try
                            {
                                strPincode2res = wc.WebReqGetPinCodeDetails(strPincode2.ToString(), RequestDS, URLPincode);
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2019", "PINCODE2 API RESPONSE",Err, URLPincode, "", strPincode2, "", strPincode2res, "", "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                XmlDocument ResponseXML = null;

                                try
                                {
                                    ResponseXML = JsonConvert.DeserializeXmlNode(strPincode2res);
                                }
                                catch (Exception er)
                                {
                                    ResponseXML = JsonConvert.DeserializeXmlNode(strPincode2res, "Data");
                                }
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2020", "PINCODE2 Response XML Conversion", Err, URLPincode, "", strPincode2, "", strPincode2res, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                DataSet ds = new DataSet();
                                ds = ConvertXMLToDataSet(ResponseXML.InnerXml.ToString());
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2021", "PINCODE2 DATASET Conversion", Err, URLPincode, "", strPincode2, "", strPincode2res, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                string City = "";
                                string District = "";
                                string State = "";

                                if (ds != null && ds.Tables.Count > 0)
                                {
                                    for (int i = 0; i < ds.Tables.Count; i++)
                                    {
                                        if (ds.Tables[i].Rows.Count > 0 && ds.Tables[i].TableName.ToString() == "ResponseData")
                                        {
                                            City = ds.Tables[i].Rows[0]["City"].ToString();
                                            District = ds.Tables[i].Rows[0]["District"].ToString();
                                            State = ds.Tables[i].Rows[0]["StateCode"].ToString();
                                            ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2022", "PINCODE2 DATA EXTRACTED", Err, URLPincode, "", strPincode2, "", strPincode2res, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                            break;
                                        }
                                    }
                                }

                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2023", "PINCODE2 XML REPLACEMENT", Err, URLPincode, "", strPincode2, "", strPincode2res, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                strDeDupeReqXML = strDeDupeReqXML.Replace("~City2", City);
                                strDeDupeReqXML = strDeDupeReqXML.Replace("~District2", District);
                                strDeDupeReqXML = strDeDupeReqXML.Replace("~State2", State);
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2024", "Pincode2 Details Retrieved Successfully", Err, URLPincode, "", strPincode2, "", strPincode2res, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                            }
                            catch (Exception ex)
                            {
                                IsValid = false;
                                Err = Err + " Get Pincode2 Details API Error: " + ex.Message.ToString() + " - Pincode2 - " + strPincode2;
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2025", "Pincode2 Processing Failed", Err, URLPincode, "", strPincode2, "", strPincode2res, "", "", "", "true");
                            }
                        }
                        else
                        {
                            strDeDupeReqXML = strDeDupeReqXML.Replace("~City2", "");
                            strDeDupeReqXML = strDeDupeReqXML.Replace("~District2", "");
                            strDeDupeReqXML = strDeDupeReqXML.Replace("~State2", "");
                            ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2026", "PINCODE2 SKIPPED", "Pincode2 is empty - placeholders replaced with empty strings", URLPincode, "", strPincode2, "", strPincode2res, "", "", "", "true");
                        }
                    }
                    catch (Exception ex)
                    {
                        IsValid = false;
                        Err = Err + " Pincode2 Processing Exception: " + ex.Message;
                        ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2027", "Pincode2 Exception", Err, URLPincode, "", strPincode2, "", strPincode2res, "", "", "", "true");
                    }
                    #endregion

                    #region Pincode3 Processing
                    try
                    {
                        if (!string.IsNullOrEmpty(strPincode3))
                        {
                            AppendText("Processing Pincode3..." + strDDRefNo + "!", Color.Yellow);
                            ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2028", "Calling API for Pincode3", Err, URLPincode, "", strPincode3, "", "", "", "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                            try
                            {
                                strPincode3res = wc.WebReqGetPinCodeDetails(strPincode3.ToString(), RequestDS, URLPincode);
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2029", "PINCODE3 API RESPONSE", Err, URLPincode, "", strPincode3, "", strPincode3res, "", "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                XmlDocument ResponseXML = null;
                                try
                                {
                                    ResponseXML = JsonConvert.DeserializeXmlNode(strPincode3res);
                                }
                                catch (Exception er)
                                {
                                    ResponseXML = JsonConvert.DeserializeXmlNode(strPincode3res, "Data");
                                }
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2030", "PINCODE3 Response XML Conversion", Err, URLPincode, "", strPincode3, "", strPincode3res, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                DataSet ds = new DataSet();
                                ds = ConvertXMLToDataSet(ResponseXML.InnerXml.ToString());
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2031", "PINCODE3 DATASET Conversion", Err, URLPincode, "", strPincode3, "", strPincode3res, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");

                                string City = "";
                                string District = "";
                                string State = "";

                                if (ds != null && ds.Tables.Count > 0)
                                {
                                    for (int i = 0; i < ds.Tables.Count; i++)
                                    {
                                        if (ds.Tables[i].Rows.Count > 0 && ds.Tables[i].TableName.ToString() == "ResponseData")
                                        {
                                            City = ds.Tables[i].Rows[0]["City"].ToString();
                                            District = ds.Tables[i].Rows[0]["District"].ToString();
                                            State = ds.Tables[i].Rows[0]["StateCode"].ToString();
                                            ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2032", "PINCODE3 DATA EXTRACTED", Err, URLPincode, "", strPincode3, "", strPincode3res, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                            break;
                                        }
                                    }
                                }
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2033", "PINCODE3 XML REPLACEMENT", Err, URLPincode, "", strPincode3, "", strPincode3res, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                strDeDupeReqXML = strDeDupeReqXML.Replace("~City3", City);
                                strDeDupeReqXML = strDeDupeReqXML.Replace("~District3", District);
                                strDeDupeReqXML = strDeDupeReqXML.Replace("~State3", State);
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2034", "Pincode3 Details Retrieved Successfully", Err, URLPincode, "", strPincode3, "", strPincode3res, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                            }
                            catch (Exception ex)
                            {
                                IsValid = false;
                                Err = Err + " Get Pincode3 Details API Error: " + ex.Message.ToString() + " - Pincode3 - " + strPincode3;
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2035", "Pincode3 Processing Failed", Err, URLPincode, "", strPincode3, "", strPincode3res, "", "", "", "true");
                            }
                        }
                        else
                        {
                            strDeDupeReqXML = strDeDupeReqXML.Replace("~City3", "");
                            strDeDupeReqXML = strDeDupeReqXML.Replace("~District3", "");
                            strDeDupeReqXML = strDeDupeReqXML.Replace("~State3", "");
                            ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2036", "PINCODE3 SKIPPED", "Pincode3 is empty - placeholders replaced with empty strings", URLPincode, "", strPincode3, "", strPincode3res, "", "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                        }
                    }
                    catch (Exception ex)
                    {
                        IsValid = false;
                        Err = Err + " Pincode3 Processing Exception: " + ex.Message;
                        ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2037", "Pincode3 Exception", Err, URLPincode, "", strPincode3, "", strPincode3res, "", "", "", "true");
                    }
                    #endregion
                }
                else
                {
                    ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2038", "PINCODE PROCESSING SKIPPED", Err, URLPincode, "", strPincode3, "", strPincode3res, "", "", "", "true");
                }
                #endregion
                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2039", "Aadhar API Starting", Err, "", "", strAadharNumber, "", "", "", "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                #region Getting Aadhar Number from API
                AppendText("Getting Aadhar Number..." + strDDRefNo + "!", Color.Orange);
                if (IsValid)
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(strAadharNumber))
                        {
                            AADNO = strAadharNumber;
                            ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2040", "Calling Aadhar API", Err, "", "", strAadharNumber, "", "", "", "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                            try
                            {
                                m = wc.WebReqGetAadharNumber(AADNO.ToString());
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2041", "AADHAR API RESPONSE", Err, "", "", strAadharNumber, "", m, "", "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                XmlDocument ResponseXML = null;
                                try
                                {
                                    ResponseXML = JsonConvert.DeserializeXmlNode(m);
                                }
                                catch (Exception er)
                                {
                                    ResponseXML = JsonConvert.DeserializeXmlNode(m, "Root");
                                }
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2042", "AADHAR Response XML Conversion", Err, "", "", strAadharNumber, "", m, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                DataSet ds = new DataSet();
                                ds = ConvertXMLToDataSet(ResponseXML.InnerXml.ToString());
                                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                                {
                                    if (ds.Tables[0].Columns.Contains("AadharNumber"))
                                    {
                                        AadhaarNumber = ds.Tables[0].Rows[0]["AadharNumber"].ToString();
                                        ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2043", "AADHAR DATA EXTRACTED", Err, "", "", strAadharNumber, "", m, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                    }
                                    else
                                    {
                                        ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2044", "AADHAR COLUMN MISSING", "AadharNumber column not found in dataset", "", "", strAadharNumber, "", m, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                    }
                                }
                                else
                                {
                                    ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2045", "AADHAR NO DATA", "Dataset is null or has no tables/rows", "", "", strAadharNumber, "", m, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                                }

                                strDeDupeReqXML = strDeDupeReqXML.Replace("~AadharNumber", AadhaarNumber);
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2046", "Aadhar Number Retrieved Successfully", "Aadhar API Completed", "", "", strAadharNumber, "", m, ResponseXML.InnerXml.ToString(), "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                            }
                            catch (Exception ex)
                            {
                                IsValid = false;
                                Err = Err + " Get Aadhar Number API Error: " + ex.Message.ToString() + " - " + m;
                                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2047", "Aadhar API Failed", Err, "", "", strAadharNumber, "", m, "", "", "", "true");
                            }
                        }
                        else
                        {
                            ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2048", "AADHAR SKIPPED", "AadharNumber is empty", "", "", strAadharNumber, "", m, "", "", "", "true");
                        }
                    }
                    catch (Exception exx)
                    {
                        IsValid = false;
                        Err = Err + " AadharNumber Value null: " + exx.Message.ToString();
                        ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2049", "AadharNumber Processing Failed ", Err, "", "", strAadharNumber, "", m, "", "", "", "true");
                    }
                }
                else
                {
                    ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2050", "AADHAR PROCESSING SKIPPED", Err, "", "", strAadharNumber, "", m, "", "", "", "true");
                }
                #endregion
                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2051", "XML to JSON Conversion Starting", Err, URLGETCIF, "", "", strDeDupeReqXML, "", "", "", "", DeDupeConfigKey.IsLogRequired ?? "false");
                #region Forming Request JSON
                AppendText("Forming Request JSON..." + strDDRefNo + "!", Color.Yellow);

                if (IsValid)
                {
                    try
                    {
                        try
                        {
                            doc.LoadXml(strDeDupeReqXML);
                        }
                        catch (Exception)
                        {
                            doc.LoadXml("<Data>" + strDeDupeReqXML + "</Data>");
                        }

                        json = JsonConvert.SerializeXmlNode(doc);
                        json = json.Replace(":null", ":\"\"");
                        json = json.Replace("\"[\\\"\\\"]\"", "[\"\"]");

                        DateTime dtNow = DateTime.Now;
                        strRequestDT = dtNow.Date.ToString("MM/dd/yyyy ") + dtNow.Hour.ToString() + ":" + dtNow.Minute.ToString() + ":" + dtNow.Second.ToString();
                        ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2052", "JSON Conversion Completed", Err, URLGETCIF, "", json, strDeDupeReqXML, "", "", strRequestDT, "", DeDupeConfigKey.IsLogRequired ?? "false");
                    }
                    catch (Exception ex)
                    {
                        IsValid = false;
                        Err = Err + " JSON Conversion Error: " + ex.Message;
                        ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2053", "JSON Conversion Failed", Err, URLGETCIF, "", json, strDeDupeReqXML, "", "", strRequestDT, "", "true");
                    }
                }
                #endregion

                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2054", "GetCIF API Call", Err, URLGETCIF, "", json, strDeDupeReqXML, "", "", strRequestDT, "", DeDupeConfigKey.IsLogRequired ?? "false");

                #region GetCIF API Call
                AppendText("GetCIF API Call Happening..." + strDDRefNo + "!", Color.Orange);

                if (IsValid)
                {
                    try
                    {
                        wc1 = new WebConnector();
                        strResponse = wc1.WebReq_SMF_Retail_Dedupe_Json_New(BrConfig, strDDRefNo, URLGETCIF, json, DeDupeConfigKey.IshttpsRequired, DeDupeConfigKey.IsSSLRequired, RequestDS, DeDupeConfigKey, out strErrorResponse);
                        wc1 = null;
                        DateTime dtNowRes = DateTime.Now;
                        ResponseDT = dtNowRes.Date.ToString("MM/dd/yyyy ") + dtNowRes.Hour.ToString() + ":" + dtNowRes.Minute.ToString() + ":" + dtNowRes.Second.ToString();
                        ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2055", "GetCIF API Call Completed", Err, URLGETCIF, "", json, strDeDupeReqXML, strResponse, "", strRequestDT, ResponseDT, DeDupeConfigKey.IsLogRequired ?? "false");
                    }
                    catch (Exception ex)
                    {
                        IsValid = false;
                        Err = Err + " API Call Error: " + ex.Message;
                        ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2056", "GetCIF API Call Failed", Err, URLGETCIF, "", json, strDeDupeReqXML, strResponse, "", strRequestDT, ResponseDT, "true");
                    }
                }
                #endregion                
                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2057", "XML Conversion Starting", Err, URLGETCIF, "", json, strDeDupeReqXML, strResponse, "", strRequestDT, ResponseDT, DeDupeConfigKey.IsLogRequired ?? "false");

                #region Response XML Conversion
                AppendText("ResponseXML Conversion Happening..." + strDDRefNo + "!", Color.Orange);

                if (!string.IsNullOrEmpty(strResponse))
                {
                    try
                    {
                        try
                        {
                            Response = JsonConvert.DeserializeXmlNode(strResponse, "");
                        }
                        catch (Exception extyu)
                        {
                            Response = JsonConvert.DeserializeXmlNode(strResponse, "Data");
                        }

                        strResponsexml = Response.InnerXml != null || Response.InnerXml != "" ? Response.InnerXml.ToString() : "";
                        ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2058", "Response XML Conversion Completed", Err, URLGETCIF, "", json, strDeDupeReqXML, strResponse, strResponsexml, strRequestDT, ResponseDT, DeDupeConfigKey.IsLogRequired ?? "false");
                    }
                    catch (Exception ex)
                    {
                        Err = Err + " XML Conversion Error: " + ex.Message;
                        ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2059", "XML Conversion Failed", Err, URLGETCIF, "", json, strDeDupeReqXML, strResponse, strResponsexml, strRequestDT, ResponseDT, "true");
                    }
                }
                #endregion
            }
            catch (WebException ex)
            {

                if (strErrorResponse != "")
                {
                    XmlDocument ResponseXML = JsonConvert.DeserializeXmlNode("{\"Response\":" + strErrorResponse + "}");
                    strResponse = ResponseXML.InnerXml.ToString();
                }

                strMsg = ex.Message.ToString();
                Err = Err + strMsg;
                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2060", "WebException Occurred", Err, URLGETCIF, "", json, strDeDupeReqXML, strResponse, strResponsexml, strRequestDT, ResponseDT, "true");

            }
            catch (Exception ex)
            {
                strMsg = ex.Message.ToString();
                Err = Err + strMsg;
                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2061", "Exception Occurred", Err, URLGETCIF, "", json, strDeDupeReqXML, strResponse, strResponsexml, strRequestDT, ResponseDT, "true");
            }
            finally
            {
                ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2062", "DB Update Happening", Err, URLGETCIF, "", json, strDeDupeReqXML, strResponse, strResponsexml, strRequestDT, ResponseDT, DeDupeConfigKey.IsLogRequired ?? "false");

                #region DB Update Happening
                AppendText("DB Update Happening..." + strDDRefNo + "!", Color.Orange);

                try
                {
                    SqlParameter[] BRResParam = null;
                    Array.Resize(ref BRResParam, 8);
                    BRResParam[0] = new SqlParameter("@DDRefNo", strDDRefNo == "" || strDDRefNo == null ? System.Convert.DBNull : strDDRefNo);
                    BRResParam[1] = new SqlParameter("@RequestTypeID", RequestTypeID == "" || RequestTypeID == null ? System.Convert.DBNull : RequestTypeID);
                    BRResParam[2] = new SqlParameter("@InputXML", strDeDupeReqXML == "" || strDeDupeReqXML == null ? System.Convert.DBNull : strDeDupeReqXML);
                    BRResParam[3] = new SqlParameter("@ResponseReceivedData", !string.IsNullOrWhiteSpace(Response?.InnerXml) ? Response.InnerXml : System.Convert.DBNull);
                    BRResParam[4] = new SqlParameter("@RequestDT", strRequestDT == "" || strRequestDT == null ? System.Convert.DBNull : strRequestDT);
                    BRResParam[5] = new SqlParameter("@ResponseDT", ResponseDT == "" || ResponseDT == null ? System.Convert.DBNull : ResponseDT);
                    BRResParam[6] = new SqlParameter("@InputJSON", json == "" || json == null ? System.Convert.DBNull : json);
                    BRResParam[7] = new SqlParameter("@ResponseJSON", strResponse == "" || strResponse == null ? System.Convert.DBNull : strResponse);

                    AppendText("Updating Response to the database : 1!", Color.Yellow);
                    DBConnect.ExecuteSPCB_NoReturn("p_SMF_UpdateDedupeResponse", BRResParam, Config.ConKey, Config.EventID);
                    AppendText("Updating Response to the database : 2!", Color.Yellow);
                    ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2063", "DB Update Completed", Err, URLGETCIF, "", json, strDeDupeReqXML, strResponse, strResponsexml, strRequestDT, ResponseDT, DeDupeConfigKey.IsLogRequired ?? "false");
                }
                catch (Exception exxx)
                {
                    //#region To Update in Quickeye DB
                    //try
                    //{
                    //    if (StartForm.AlertConString != "")
                    //    {
                    //        DateTime dtNowRes = DateTime.Now;
                    //        string strExceptionDT = dtNowRes.Date.ToString("MM/dd/yyyy ") + dtNowRes.Hour.ToString() + ":" + dtNowRes.Minute.ToString() + ":" + dtNowRes.Second.ToString() + ":" + dtNowRes.Millisecond.ToString();

                    //        SqlParameter[] BRResParam2 = null;
                    //        Array.Resize(ref BRResParam2, 7);
                    //        BRResParam2[0] = new SqlParameter("@BankID", Config.BankID);
                    //        BRResParam2[1] = new SqlParameter("@EventID", Config.EventID);
                    //        BRResParam2[2] = new SqlParameter("@EventName", Config.EventName);
                    //        BRResParam2[3] = new SqlParameter("@ExceptionMessage", exxx.Message.ToString());
                    //        BRResParam2[4] = new SqlParameter("@URL", Config.URL);
                    //        BRResParam2[5] = new SqlParameter("@ExceptionOn", strExceptionDT);
                    //        BRResParam2[6] = new SqlParameter("@EnquiryRequestOn", strRequestDT == "" || strRequestDT == null ? System.Convert.DBNull : strRequestDT);

                    //        DBConnect.ExecuteSPCC_NoReturn("p_UpdateAPIExceptionAlerts", BRResParam2, StartForm.AlertConString, Config.EventID);
                    //    }
                    //}
                    //catch (Exception ex)
                    //{
                    //    AppendText("API Exception : " + strDDRefNo + "... ErrorMsg " + ex.Message.ToString() + " - " + DateTime.Now.ToString() + "!", Color.Red);
                    //}

                    //AppendText("API Exception : " + strDDRefNo + "... ErrorMsg " + exxx.Message.ToString() + " - " + DateTime.Now.ToString() + "!", Color.Red);
                    //#endregion

                    Err = Err + exxx.Message;
                    ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2064", "DB Update Exception", Err, URLGETCIF, "", json, strDeDupeReqXML, strResponse, strResponsexml, strRequestDT, ResponseDT, "true");

                    SqlParameter[] BRResParam = null;
                    Array.Resize(ref BRResParam, 9);
                    BRResParam[0] = new SqlParameter("@DDRefNo", strDDRefNo == "" || strDDRefNo == null ? System.Convert.DBNull : strDDRefNo);
                    BRResParam[1] = new SqlParameter("@InputXML", strDeDupeReqXML == "" || strDeDupeReqXML == null ? System.Convert.DBNull : strDeDupeReqXML);
                    BRResParam[2] = new SqlParameter("@ErrorDesc", string.IsNullOrEmpty(Err) ? System.Convert.DBNull : Err + (exxx?.InnerException?.Message != null ? "---Inner Exception---" + exxx.InnerException.Message : ""));
                    BRResParam[3] = new SqlParameter("@IsStopRetreival", "0");
                    BRResParam[4] = new SqlParameter("@ResponseReceivedData", Response == null ? System.Convert.DBNull : Response.InnerXml.ToString());
                    BRResParam[5] = new SqlParameter("@RequestDT", strRequestDT == "" || strRequestDT == null ? System.Convert.DBNull : strRequestDT);
                    BRResParam[6] = new SqlParameter("@ResponseDT", ResponseDT == "" || ResponseDT == null ? System.Convert.DBNull : ResponseDT);
                    BRResParam[7] = new SqlParameter("@InputJSON", json == "" || json == null ? System.Convert.DBNull : json);
                    BRResParam[8] = new SqlParameter("@ResponseJSON", strResponse == "" || strResponse == null ? System.Convert.DBNull : strResponse);

                    AppendText("Updating Response to the database : 3!", Color.Yellow);
                    DBConnect.ExecuteSPCB_NoReturn("p_SMF_UpdateDDErrorLog", BRResParam, Config.ConKey, Config.EventID);
                    AppendText("Updating Response to the database : 4!", Color.Yellow);
                    ErrorLog.CommanLogForALLForm(Config.EventID, strLogFileName, "2065", "DB Update Completed (Error Log)", Err, URLGETCIF, "", json, strDeDupeReqXML, strResponse, strResponsexml, strRequestDT, ResponseDT, DeDupeConfigKey.IsLogRequired ?? "false");
                }
                finally
                {
                    ResponseDT = "";
                    strRequestDT = "";
                    strResponse = "";
                    strResponsexml = "";
                    strMsg = "";
                    Err = "";
                    strDDRefNo = "";
                    strDeDupeReqXML = "";
                    RequestTypeID = "";
                    json = "";
                    strAadharNumber = "";
                    strPincode1 = "";
                    strPincode2 = "";
                    strPincode3 = "";
                    strPincode1res = "";
                    strPincode2res = "";
                    strPincode3res = "";
                    strErrorResponse = "";
                    strLogFileName = "";
                    AadhaarNumber = "";
                    AADNO = "";
                    m = "";
                    URLGETCIF = "";
                    URLPincode = "";
                    URL = null;
                    Response = null;
                    doc = null;
                    wc1 = null;
                }
                #endregion

                Interlocked.Increment(ref TaskCount);
                StartForm.ApplicationProcessCount = TaskCount;
            }

            return true;
        }
        public DeDupeCls? getDeDupeConfig(BRIntegratorConfig BrConfig)
        {
            DeDupeCls? DeDupeConfig = null;
            DataSet? DsDeDupeCon = null;
            try
            {
                DsDeDupeCon = new DataSet();
                DeDupeConfig = new DeDupeCls();
                SqlParameter[]? BRResParam = null;
                Array.Resize(ref BRResParam, 2);
                BRResParam[0] = new SqlParameter("@BankID", BrConfig.BankID == "" || BrConfig.BankID == null ? System.Convert.DBNull : BrConfig.BankID);
                BRResParam[1] = new SqlParameter("@EventID", BrConfig.EventID == "" || BrConfig.EventID == null ? System.Convert.DBNull : BrConfig.EventID);
                DsDeDupeCon = DBConnect.ExecuteBRSP_Return("p_GetEventConfigDetails", BRResParam);
                DsDeDupeCon.DataSetName = "ds_EventConfig";
                DsDeDupeCon.Tables[0].TableName = "dt_EventConfig";

                if (DsDeDupeCon != null)
                {
                    if (DsDeDupeCon.Tables[0].Rows.Count > 0)
                    {
                        for (int i = 0; i < DsDeDupeCon.Tables[0].Rows.Count; i++)
                        {

                            if (DsDeDupeCon.Tables[0].Rows[i]["ConfigKey"].ToString().ToUpper() == "REGION")
                            {
                                DeDupeConfig.Region = Tls.Decrypt(DsDeDupeCon.Tables[0].Rows[i]["ConfigValue"].ToString());
                            }
                            else if (DsDeDupeCon.Tables[0].Rows[i]["ConfigKey"].ToString().ToUpper() == "ISHTTPSREQUIRED")
                            {
                                if (Tls.Decrypt(DsDeDupeCon.Tables[0].Rows[i]["ConfigValue"].ToString()) == "")
                                {
                                    DeDupeConfig.IshttpsRequired = "false";
                                }
                                else
                                {
                                    DeDupeConfig.IshttpsRequired = Tls.Decrypt(DsDeDupeCon.Tables[0].Rows[i]["ConfigValue"].ToString());
                                }
                            }
                            else if (DsDeDupeCon.Tables[0].Rows[i]["ConfigKey"].ToString().ToUpper() == "ISSSLREQUIRED")
                            {
                                if (Tls.Decrypt(DsDeDupeCon.Tables[0].Rows[i]["ConfigValue"].ToString()) == "")
                                {
                                    DeDupeConfig.IsSSLRequired = "false";
                                }
                                else
                                {
                                    DeDupeConfig.IsSSLRequired = Tls.Decrypt(DsDeDupeCon.Tables[0].Rows[i]["ConfigValue"].ToString());
                                }
                            }
                            else if (DsDeDupeCon.Tables[0].Rows[i]["ConfigKey"].ToString().ToUpper() == "ISLOGREQUIRED")
                            {
                                if (Tls.Decrypt(DsDeDupeCon.Tables[0].Rows[i]["ConfigValue"].ToString()) == "")
                                {
                                    DeDupeConfig.IsLogRequired = "false";
                                }
                                else
                                {
                                    DeDupeConfig.IsLogRequired = Tls.Decrypt(DsDeDupeCon.Tables[0].Rows[i]["ConfigValue"].ToString());
                                }
                            }
                            else if (DsDeDupeCon.Tables[0].Rows[i]["ConfigKey"].ToString().ToUpper() == "ISAPILOGREQUIRED")
                            {
                                if (Tls.Decrypt(DsDeDupeCon.Tables[0].Rows[i]["ConfigValue"].ToString()) == "")
                                {
                                    DeDupeConfig.IsAPILogRequired = "false";
                                }
                                else
                                {
                                    DeDupeConfig.IsAPILogRequired = Tls.Decrypt(DsDeDupeCon.Tables[0].Rows[i]["ConfigValue"].ToString());
                                }
                            }
                        }
                    }
                    else
                    {
                        AppendText("p_GetEventConfigDetails sp return empty reuslt", Color.Red);
                    }

                }
            }
            catch (Exception ex)
            {
                AppendText(ex.Message, Color.Red);
            }
            return DeDupeConfig;
        }

        private void btnConfiguration_Click(object sender, EventArgs e)
        {
            frmCIFDedupeAppConfigurationcs CCConfig = new frmCIFDedupeAppConfigurationcs(BrConfig);
            CCConfig.Show();
        }
        public DataSet ConvertXMLToDataSet(string xmlData)
        {
            StringReader stream = null;
            XmlTextReader reader = null;
            try
            {
                DataSet xmlDS = new DataSet();
                stream = new StringReader(xmlData);
                // Load the XmlTextReader from the stream
                reader = new XmlTextReader(stream);
                xmlDS.ReadXml(reader);
                return xmlDS;
            }
            catch
            {
                return null;
            }
            finally
            {
                if (reader != null) reader.Close();
            }

        }

        private void frmDeDupeGetCIF_Resize(object sender, EventArgs e)
        {
            if (FormWindowState.Minimized == this.WindowState)
            {
                notifyIcon1.Visible = false;
                this.Hide();
            }
            else if (FormWindowState.Normal == this.WindowState)
            {
                notifyIcon1.Visible = false;
            }
        }

        private void copyBtn_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(rtbApplicationStatus.Text);
        }

        private void lnkChkConfig_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string url = "";
            try
            {
                url = BrConfig.URL.Split(';')[0].ToString();
                string Response = wc.WebReqDeDupPost(BrConfig, "12345", url.ToString(), "{\"Data\":{\"Individual\":{\"Type\":\"\",\"BranchId\":\"\",\"NamePrefix\":\"\",\"FirstName\":\"\",\"MiddleName\":\"\",\"LastName\":\"\",\"MotherNamePrefix\":\"\",\"MotherMaidenName\":\"\",\"MotherMiddleName\":\"\",\"MotherLastName\":\"\",\"FatherNamePrefix\":\"\",\"FatherName\":\"\",\"FatherMiddleName\":\"\",\"FatherLastName\":\"\",\"Caste\":\"\",\"Religion\":\"\",\"MaritalStatus\":\"\",\"SpouseNamePrefix\":\"\",\"SpouseName\":\"\",\"SpouseMiddleName\":\"\",\"SpouseLastName\":\"\",\"Gender\":\"F\",\"DateAndPlaceOfBirth\":{\"BirthDt\":\"\",\"CityOfBirth\":\"\",\"CountryOfBirth\":\"\"},\"ResidentialStatus\":\"\",\"Verifier\":{\"Name\":\"\",\"Id\":\"\",\"OrganizationName\":\"\",\"Designation\":\"\",\"OrganizationCode\":\"\",\"VerificationDate\":\"\",\"VerificationDoctype\":\"\",\"CKYCAccountType\":\"\",\"CKYCApplicationType\":\"\"},\"Document\":[{\"Name\":\"\",\"Type\":\"\",\"IdentityNumber\":\"\",\"Category\":\"\",\"SubCategory\":\"\",\"IssuedBy\":\"\",\"PlaceOfIssue\":\"\",\"Content\":\"\"},{\"Name\":\"\",\"Type\":\"\",\"IdentityNumber\":\"\",\"Category\":\"\",\"SubCategory\":\"\",\"IssuedBy\":\"\",\"PlaceOfIssue\":\"\",\"Content\":\"\"},{\"Name\":\"\",\"Type\":\"\",\"IdentityNumber\":\"\",\"Category\":\"\",\"SubCategory\":\"\",\"IssuedBy\":\"\",\"PlaceOfIssue\":\"\",\"Content\":\"\"},{\"Name\":\"\",\"Type\":\"\",\"IdentityNumber\":\"\",\"Category\":\"Doc4\",\"SubCategory\":\"\",\"IssuedBy\":\"\",\"PlaceOfIssue\":\"\",\"Content\":\"\"},{\"Name\":\"\",\"Type\":\"\",\"IdentityNumber\":\"\",\"Category\":\"Doc5\",\"SubCategory\":\"\",\"IssuedBy\":\"\",\"PlaceOfIssue\":\"\",\"Content\":\"\"},{\"Name\":\"\",\"Type\":\"\",\"IdentityNumber\":\"\",\"Category\":\"Doc6\",\"SubCategory\":\"\",\"IssuedBy\":\"\",\"PlaceOfIssue\":\"\",\"Content\":\"\"}],\"UCIC\":\"\",\"LoanApplied\":{\"EMI\":\"\",\"Type\":\"\"},\"YearsAtCurrentAddress\":\"\",\"OwnershipStatus\":\"\",\"ContactDetails\":{\"ContactDetails\":[{\"PostalAddress\":{\"Address4\":\"\",\"GeoLocation\":{\"Latitude\":\"\",\"Longitude\":\"\"}}},{\"MobileNumber\":\"\",\"PostalAddress\":{\"Type\":\"P\",\"Address1\":\"\",\"Address2\":\"\",\"Address4\":\"\",\"Taluka\":\"\",\"District\":\"\",\"City\":\"\",\"Landmark\":\"\",\"State\":\"\",\"Country\":\"\",\"PostCode\":\"\",\"GeoLocation\":{\"Latitude\":\"\",\"Longitude\":\"\"}}},{\"MobileNumber\":\"\",\"PostalAddress\":{\"Type\":\"R\",\"Address1\":\"\",\"Address4\":\"\",\"Taluka\":\"\",\"District\":\"\",\"City\":\"\",\"State\":\"\",\"Country\":\"\",\"PostCode\":\"\",\"GeoLocation\":{\"Latitude\":\"\",\"Longitude\":\"\"}}}]},\"FaxNumber\":\"\",\"RiskRating\":\"\",\"MoneyRiskCode\":\"\",\"YearsOfSelfEmployment\":\"0\",\"SMSRegistration\":\"\",\"SMSCustomer\":\"\",\"EducationQualification\":\"\",\"Form60\":\"\",\"Form61\":\"\",\"KYCType\":\"\",\"PPI\":\"\",\"Party\":{\"ChildDependent\":\"0\",\"OrganizationName\":\"\",\"Status\":\"\",\"Designation\":\"\",\"AdultDependent\":\"\",\"EmailAddress\":\"\",\"Name\":\"\",\"Role\":\"\",\"UCIC\":\"\",\"Occupation\":\"HW\",\"Type\":\"\",\"AnnualNetIncome\":\"\",\"MobileNumber\":\"\",\"CommunicationAddressType\":\"R\",\"Relationship\":\"\",\"AlternateMobileNumber\":\"\",\"EmployeeId\":\"\",\"MonthlyIncome\":\"\"},\"CustomerCode\":\"1\",\"InternetBanking\":\"\",\"Form15H\":\"\",\"Hobbies\":\"\",\"RelationshipStatus\":\"\",\"BSR4Level\":\"[\\\"\\\"]\",\"NetWorth\":\"\",\"Insurance\":{\"OrganizationName\":\"\",\"Type\":\"\",\"IdentityNumber\":\"\"},\"EKYCFlag\":\"\",\"MobileBankingFlag\":\"\",\"EmailStatement\":\"\",\"AddressProof\":\"\",\"PermanentAddressType\":\"\",\"PermanentAddressProofType\":\"\",\"PermanentAddressProofNumber\":\"\",\"MailingAddressType\":\"\",\"MailingPermanentAddressFlag\":\"P\",\"MailingAddressProofNumber\":\"\",\"MailingAddressProofType\":\"\",\"OfficeAddressType\":\"\",\"MonthsOfSelfEmployment\":\"0\",\"KYC\":{\"Declaration\":\"\"},\"Remarks\":{\"HouseHold\":\"\"},\"FATCACompliance\":\"\",\"FATCAAddressType\":\"\",\"AMLScreening\":\"\",\"PhysicalStatus\":\"\",\"Area\":\"\",\"WorkingFamilyMembers\":\"\",\"EmployeeName\":\"\",\"CreateDateTime\":\"\",\"MobileRelationDetails\":\"\",\"TicketNumber\":\"\",\"DateUpdated\":\"\",\"ConsentFlag\":\"\",\"DeviationApprovedFlag\":\"\",\"CompleteName\":\"\",\"Remark\":\"\",\"Source\":\"BR.NET\",\"PoliticallyExposedPerson\":\"\",\"CountryOfResidence\":\"IN\",\"SBUCode\":\"\",\"TDS\":\"\",\"Notification\":\"\",\"MobileNumberOwner\":\"\",\"Form15G\":\"\",\"CCM\":{\"MinorityCode\":\"\",\"IdentificaitonType\":\"\",\"FamilyMembersCount\":\"\",\"TotalExperience\":\"0\",\"Reference\":{\"Date\":\"\",\"AccountNumber\":\"\"},\"EmployeeNumber\":\"\",\"DNDEmailAddress\":\"\",\"Name\":\"\",\"DistanceFromBranch\":\"\",\"PostalAddress\":{\"Type\":\"\",\"Address1\":\"\",\"Address2\":\"\",\"Address3\":\"\",\"Address4\":\"\",\"Taluka\":\"\",\"District\":\"\",\"City\":\"\",\"Landmark\":\"\",\"State\":\"\",\"Country\":\"\",\"PostCode\":\"\",\"GeoLocation\":{\"Latitude\":\"\",\"Longitude\":\"\"}},\"FinancialAsset\":{\"NetWorthAsset\":\"\",\"FinancialAsset\":\"[\\\"\\\"]\"},\"AuthorizerName\":\"\",\"ReasonForLocation\":\"\",\"CustomerFeedback\":\"\",\"WeakerSectorCode\":\"\",\"CKYCModifiedDate\":\"\"},\"IdentificationType\":[{\"IdentityType\":\"AADHAR\",\"IdentityNumber\":\"\"},{\"IdentityType\":\"DrivingLicense\",\"IdentityNumber\":\"\"},{\"IdentityType\":\"PAN\",\"IdentityNumber\":\"\"},{\"IdentityType\":\"PassPort\",\"IdentityNumber\":\"\"},{\"IdentityType\":\"RATIONCARD\",\"IdentityNumber\":\"\"},{\"IdentityType\":\"Voter\",\"IdentityNumber\":\"\"}],\"DOBRelation\":\"\",\"OtherBankAccount\":\"\",\"UserId\":\"S8001\",\"ElectronicBillPayment\":\"\",\"DND\":\"\"}}}", DeDupeConfigKey.IshttpsRequired, DeDupeConfigKey.IsSSLRequired, SampleData(), DeDupeConfigKey);
                MessageBox.Show(Response + ",url:" + BrConfig.URL.ToString());
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message.ToString() + ",url:" + url.ToString());

            }
            catch (WebException ex)
            {
                MessageBox.Show(ex.Message.ToString() + ",url:" + url.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString() + ",url:" + url.ToString());
            }
        }

        public static DataSet SampleData()
        {
            DataTable table1 = new DataTable("RequestData");

            table1.Columns.Add("RequestTypeID");
            table1.Columns.Add("InputXML");
            table1.Columns.Add("DDRefNo");
            table1.Columns.Add("H_UserID");
            table1.Columns.Add("H_X-Correlation-ID");
            table1.Columns.Add("H_X-From-ID");
            table1.Columns.Add("H_X-Request-ID");
            table1.Columns.Add("H_X-To-ID");
            table1.Columns.Add("AadharNumber");
            string S = File.ReadAllText(ConfigurationManager.AppSettings["Header"].ToString() + "Getcif.txt");
            table1.Rows.Add("PUTCUSTMODIFY", S, "12345678", "IEXCEED", "DIG123456789012", "CRM", "IEXCEED", "IEXCEED", "100006233146");
            DataSet set = new DataSet("APIRequestData");
            set.Tables.Add(table1);

            return set;
        }
    }
}
