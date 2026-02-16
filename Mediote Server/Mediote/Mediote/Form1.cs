using System.Runtime.InteropServices;
using Windows.Media;

namespace Mediote {
    public partial class Form : System.Windows.Forms.Form {

        Control control;
        public Form() {
            AllocConsole();
            InitializeComponent();
            control = new Control();
            if(control.noSessions) {
                Text = "Mediote - waiting for media sessions";
            }
            else {
                var waiter = control.t.GetAwaiter();
                waiter.OnCompleted(() => startControl()); 
            }
        }

        void startControl() {

            control.media += setMedia;
            control.sessionsChanged += updateSessions;
            control.sessionsClosed += noSessions;
            control.positionChanged += updatePosition;
            control.init();
            FormClosing += closing;
            control.comms.connected += deviceConnected;
            control.comms.disconnected += deviceDisconnected;
        }

        private void deviceDisconnected(object? sender, EventArgs e) {
            Invoke(() => deviceLabel.Text = "no device connected");
        }

        private void deviceConnected(object? sender, EventArgs e) {
            Invoke(() => deviceLabel.Text = "connected device: " + sender);
        }

        private void closing(object? sender, FormClosingEventArgs e) {
            Environment.Exit(0);
        }

        private void updatePosition(object? sender, EventArgs e) {
            if(IsHandleCreated) {
                if(!IsDisposed)
                    BeginInvoke(() => {
                        if(!positionBar.IsDisposed) positionBar.Value = (int)(positionBar.Maximum * control.progress);
                    }
                    );
            }
        }

        private void noSessions(object? sender, EventArgs e) {
            Invoke(() => Text = "Mediote - waiting for media sessions");
            Invoke(reset);
        }


        public void sessionWaiter() {
            Task.Run(() => {
                while(control.noSessions) {
                    Thread.Sleep(100);
                }
                startControl();
                Invoke(() => Text = "Mediote");
            });
        }

        bool init;
        void updateAppName() {
            control.checkIndex();
            currentApp.Text = "source: " + control.appName;

            if(applications.SelectedIndices.Count > 0 &&
                !applications.SelectedIndices.Contains(control.appIndex))
                applications.SelectedIndices.Add(control.appIndex);

            init = true;
        }

        private void updateSessions(object? sender, EventArgs e) {

            Invoke(() => {
                string[]? sessions = sender as string[];

                if(sessions != null && sessions.Count() > 0) {
                    foreach(string s in sessions) {
                        if(!applications.Items.ContainsKey(s)) {
                            ListViewItem item = new ListViewItem(s);
                            item.Name = s;
                            applications.Items.Add(item);

                        }
                    }
                    Text = "Mediote";
                }

                foreach(ListViewItem i in applications.Items) {
                    bool remove = true;
                    for(int j = 0; j < sessions.Length; j++) {
                        if(sessions[j].Equals(i.Text)) remove = false;
                    }
                    if(remove) {

                        applications.Items.Remove(i);

                        if(currentApp.Text.Contains(i.Text)) {
                            control.changeApp(0);
                        }
                    }
                }

                applications.Update();
                if(!init) updateAppName();
            });

        }

        void reset() {
            mediaInfo.Text = "";
            applications.Clear();
            currentApp.Text = "source: ";
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e) {
            if(applications.SelectedIndices.Count > 0) {
                int i = applications.SelectedIndices[0];
                if(control.appIndex != i) {
                    control.changeApp(applications.SelectedIndices[0]);

                }
            }

        }

        private void setMedia(object? sender, EventArgs e) {
            string[]? p = sender as string[];

            Invoke(() => {
                mediaInfo.Text = p[0] + "\n" + p[1];
                if(applications.Items.Count > 0)
                    updateAppName();
            });
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool AllocConsole();

        private void play_Click(object sender, EventArgs e) {
            if(control.playing)
                control.pause();
            else control.play();
        }

        private void Form_Load_1(object sender, EventArgs e) {
            if(control.noSessions)
                sessionWaiter();
            AutoScaleMode = AutoScaleMode.Dpi;

        }

        private void next_Click(object sender, EventArgs e) {
            control.next();
        }

        private void previous_Click(object sender, EventArgs e) {
            control.previous();
        }

        private void appLabel_Click(object sender, EventArgs e) {

        }

        private void button1_Click(object sender, EventArgs e) {
            if(control.comms != null && control.comms.deviceConnected)
                control.comms.disconnect();
        }
    }
}
