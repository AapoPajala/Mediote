namespace Mediote {
    partial class Form {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if(disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            play = new Button();
            next = new Button();
            previous = new Button();
            applications = new ListView();
            mediaInfo = new Label();
            appLabel = new Label();
            currentApp = new Label();
            positionBar = new ProgressBar();
            disconnect = new Button();
            deviceLabel = new Label();
            SuspendLayout();
            // 
            // play
            // 
            play.Location = new Point(251, 347);
            play.Name = "play";
            play.Size = new Size(108, 35);
            play.TabIndex = 0;
            play.Text = "play/pause";
            play.UseVisualStyleBackColor = true;
            play.Click += play_Click;
            // 
            // next
            // 
            next.Location = new Point(365, 347);
            next.Name = "next";
            next.Size = new Size(108, 35);
            next.TabIndex = 1;
            next.Text = "next";
            next.UseVisualStyleBackColor = true;
            next.Click += next_Click;
            // 
            // previous
            // 
            previous.Location = new Point(137, 347);
            previous.Name = "previous";
            previous.Size = new Size(108, 35);
            previous.TabIndex = 2;
            previous.Text = "previous";
            previous.UseVisualStyleBackColor = true;
            previous.Click += previous_Click;
            // 
            // applications
            // 
            applications.Location = new Point(12, 43);
            applications.MultiSelect = false;
            applications.Name = "applications";
            applications.ShowGroups = false;
            applications.Size = new Size(121, 158);
            applications.TabIndex = 4;
            applications.UseCompatibleStateImageBehavior = false;
            applications.View = View.List;
            applications.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // mediaInfo
            // 
            mediaInfo.AutoSize = true;
            mediaInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            mediaInfo.Location = new Point(12, 253);
            mediaInfo.MaximumSize = new Size(0, 100);
            mediaInfo.Name = "mediaInfo";
            mediaInfo.Size = new Size(100, 21);
            mediaInfo.TabIndex = 5;
            mediaInfo.Text = "MEDIAINFO";
            // 
            // appLabel
            // 
            appLabel.AutoSize = true;
            appLabel.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            appLabel.Location = new Point(12, 9);
            appLabel.Name = "appLabel";
            appLabel.Size = new Size(93, 21);
            appLabel.TabIndex = 6;
            appLabel.Text = "applications";
            appLabel.Click += appLabel_Click;
            // 
            // currentApp
            // 
            currentApp.AutoSize = true;
            currentApp.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            currentApp.Location = new Point(154, 43);
            currentApp.Name = "currentApp";
            currentApp.Size = new Size(67, 21);
            currentApp.TabIndex = 7;
            currentApp.Text = "source: ";
            // 
            // positionBar
            // 
            positionBar.Location = new Point(12, 318);
            positionBar.Name = "positionBar";
            positionBar.Size = new Size(566, 23);
            positionBar.TabIndex = 8;
            // 
            // disconnect
            // 
            disconnect.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            disconnect.Location = new Point(154, 152);
            disconnect.Name = "disconnect";
            disconnect.Size = new Size(105, 34);
            disconnect.TabIndex = 10;
            disconnect.Text = "disconnect";
            disconnect.UseVisualStyleBackColor = true;
            disconnect.Click += button1_Click;
            // 
            // deviceLabel
            // 
            deviceLabel.AutoSize = true;
            deviceLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deviceLabel.Location = new Point(154, 116);
            deviceLabel.Name = "deviceLabel";
            deviceLabel.Size = new Size(168, 21);
            deviceLabel.TabIndex = 9;
            deviceLabel.Text = "no device connected";
            // 
            // Form
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(590, 450);
            Controls.Add(disconnect);
            Controls.Add(deviceLabel);
            Controls.Add(positionBar);
            Controls.Add(currentApp);
            Controls.Add(appLabel);
            Controls.Add(mediaInfo);
            Controls.Add(applications);
            Controls.Add(previous);
            Controls.Add(next);
            Controls.Add(play);
            Name = "Form";
            Text = "Mediote";
            Load += Form_Load_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button play;
        private Button next;
        private Button previous;
        private ListView applications;
        private Label mediaInfo;
        private Label appLabel;
        private Label currentApp;
        private ProgressBar positionBar;
        private Button disconnect;
        private Label deviceLabel;
    }
}
