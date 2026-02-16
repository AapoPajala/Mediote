using System;

using Windows.Media;
using Windows.Media.Control;
using Status = Windows.Media.Control.GlobalSystemMediaTransportControlsSessionPlaybackStatus;
using Manager = Windows.Media.Control.GlobalSystemMediaTransportControlsSessionManager;
using Session = Windows.Media.Control.GlobalSystemMediaTransportControlsSession;
using Properties = Windows.Media.Control.GlobalSystemMediaTransportControlsSessionMediaProperties;
using System.Diagnostics;
using InTheHand.Net;
using Windows.Devices.Bluetooth;
using InTheHand.Net.Sockets;

namespace Mediote {
    public class Control {

        SystemMediaTransportControls SMTC;
        Session session;
        Manager manager;
        public event EventHandler media, sessionsChanged, sessionsClosed, positionChanged;
        List<Session> sessions;
        public bool noSessions;
        public Task t;
        public float progress;
        Process process;
        public Communications comms;
        public Control() {
            t = Task.Run(() => {
                var managerRequest = Manager.RequestAsync();
                managerRequest.Wait();
                manager = managerRequest.GetResults();
            });

            comms = new Communications(this);

            var waiter = t.GetAwaiter();

            waiter.OnCompleted(() => {

                

                if(manager.GetSessions().Count < 1) {
                    noSessions = true;
                    manager.SessionsChanged += activate;
                    return;
                }
                else initialize();

            });
            
        }

        void initialize() {
            session = manager.GetSessions()[0];
            playing = session.GetPlaybackInfo().PlaybackStatus == Status.Playing;
            session.MediaPropertiesChanged += mediaChanged;
            manager.SessionsChanged += applications;
            sessions = getSessions();
            appIndex = checkIndex();
            media += sendInfo;

            getProcess();

            Thread thread = new Thread(updatePosition);
            thread.Start();

        }
        
        void getProcess() {
            process = new Process();
            string sessionProcess = sessions[appIndex].SourceAppUserModelId.Replace(".exe", "");

            foreach(var pro in Process.GetProcessesByName(sessionProcess)) {
                
                if(pro.ProcessName.Contains(sessionProcess)) {
                    process = pro;
                    break;
                }
            }
        }

        string currentMedia;

        public void updatePosition() {
            while(true) {

                var prop = session.TryGetMediaPropertiesAsync();
                prop.Wait();

                if(prop.GetResults().Title != currentMedia)
                    getInfo();


                if(manager.GetSessions().Count != sessions.Count) {
                    updateSessions();
                }

                double p = session.GetTimelineProperties().Position.TotalMilliseconds;
                double e = session.GetTimelineProperties().MaxSeekTime.TotalMilliseconds;

                progress = (float)(p / e);
                //Console.WriteLine(p + " " + e);
                positionChanged.Invoke(this, EventArgs.Empty);
                
                Thread.Sleep(50);
            }
        }


        private void activate(Manager sender, SessionsChangedEventArgs args) {
            if(manager.GetSessions().Count > 0) {
                noSessions = false;
                initialize();
                manager.SessionsChanged -= activate;
            }
        }

        public int checkIndex() {
            int i = -1;
            foreach(var s in sessions) {
                if(session != null && session.SourceAppUserModelId.Equals(s.SourceAppUserModelId)) {
                    i = sessions.IndexOf(s);
                    appName = session.SourceAppUserModelId;
                }
            }
            return i;
        }

        public List<Session> getSessions() {
            List<Session> s = new List<Session>();
            foreach(Session ss in manager.GetSessions()) {
                s.Add(ss);
            }
            return s;
        }

        public void init() {
            Task.Run(() => {
                getInfo();
                updateSessions();
            });
        }

        private void sendInfo(object? sender, EventArgs e) {
            
        }

        public int appIndex;
        public string appName;
        public void changeApp(int index) {
            if(index < sessions.Count) {
                appIndex = index;

                session = sessions[index];

                playing = session.GetPlaybackInfo().PlaybackStatus == Status.Playing;

                getInfo();
            }
        }

        public void changeApp(string name) {
            foreach(Session s in sessions) {
                if(s.SourceAppUserModelId.Equals(name)) {
                    changeApp(sessions.IndexOf(s));
                    break;
                }
            }
        }

        private void applications(Manager sender, SessionsChangedEventArgs args) {
            updateSessions();   
        }

        public void updateSessions() {
            sessions = getSessions();
            string[] apps = new string[sessions.Count];

            for(int i = 0; i < sessions.Count; i++) {
                Session s = sessions[i];
                apps[i] = sessions[i].SourceAppUserModelId;
                if(comms.deviceConnected) {
                    comms.sendSession(apps[i]);
                }
            }

            sessionsChanged?.Invoke(apps, EventArgs.Empty);

            if(manager.GetSessions().Count < 1) {
                noSessions = true;
                sessionsClosed.Invoke(this, EventArgs.Empty);
            } else if(noSessions) {
                initialize();
                noSessions = false;
            }
            
            if(sessions.Count > 0)
                getInfo();
        }

        private void mediaChanged(Session sender, MediaPropertiesChangedEventArgs args) {
            playing = sender.GetPlaybackInfo().PlaybackStatus == Status.Playing;

            if(manager.GetSessions().Count > 0)
                getInfo();
        }

        
        public async void getInfo() {

            if(session != null) {
                var prop = session.TryGetMediaPropertiesAsync();
                prop.Wait();
                string[] props = {
                prop.GetResults().Title, prop.GetResults().Artist
            };

                currentMedia = props[0];

                checkIndex();
                //Console.WriteLine(props[0]);
                media.Invoke(props, EventArgs.Empty);

                if(comms != null && comms.deviceConnected)
                    comms.sendMediaInfo(props[1], props[0]);

            }
        }

        



        public async void pause() {
            if(!noSessions)
                playing = !await session.TryPauseAsync();
        }

        public void playpause() {
            if(!noSessions) {
                var w = session.TryTogglePlayPauseAsync().GetAwaiter();
                w.OnCompleted(() => playing = session.GetPlaybackInfo().PlaybackStatus == Status.Playing);   
            }
        }

        public async void play() {
            if(!noSessions)
                playing = await session.TryPlayAsync();
        }

        public async void next() {
            if(!noSessions)
                await session.TrySkipNextAsync();
        }

        public async void previous() {
            if(!noSessions)
                await session.TrySkipPreviousAsync();
        }
        

        

        public bool playing;

    }
}
