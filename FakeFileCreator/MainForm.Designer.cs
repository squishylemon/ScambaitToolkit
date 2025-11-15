
namespace FakeFileCreator
{
    partial class MainForm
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
            this.btnDocuments = new System.Windows.Forms.Button();
            this.btnPictures = new System.Windows.Forms.Button();
            this.btnVideos = new System.Windows.Forms.Button();
            this.btnMusic = new System.Windows.Forms.Button();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.sidepanel = new System.Windows.Forms.Panel();
            this.filestogenerateTextbox = new System.Windows.Forms.TextBox();
            this.ftogeneratelable = new System.Windows.Forms.Label();
            this.filesprocessedlabel = new System.Windows.Forms.Label();
            this.populate_drive = new System.Windows.Forms.Button();
            this.sidepanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnDocuments
            // 
            this.btnDocuments.Location = new System.Drawing.Point(12, 12);
            this.btnDocuments.Name = "btnDocuments";
            this.btnDocuments.Size = new System.Drawing.Size(212, 23);
            this.btnDocuments.TabIndex = 0;
            this.btnDocuments.Text = "Create Fake Documents";
            this.btnDocuments.UseVisualStyleBackColor = true;
            this.btnDocuments.Click += new System.EventHandler(this.btnDocuments_Click);
            // 
            // btnPictures
            // 
            this.btnPictures.Location = new System.Drawing.Point(12, 41);
            this.btnPictures.Name = "btnPictures";
            this.btnPictures.Size = new System.Drawing.Size(212, 23);
            this.btnPictures.TabIndex = 1;
            this.btnPictures.Text = "Create Fake Pictures";
            this.btnPictures.UseVisualStyleBackColor = true;
            this.btnPictures.Click += new System.EventHandler(this.btnPictures_Click);
            // 
            // btnVideos
            // 
            this.btnVideos.Location = new System.Drawing.Point(12, 70);
            this.btnVideos.Name = "btnVideos";
            this.btnVideos.Size = new System.Drawing.Size(212, 23);
            this.btnVideos.TabIndex = 2;
            this.btnVideos.Text = "Create Fake Vidoes";
            this.btnVideos.UseVisualStyleBackColor = true;
            // 
            // btnMusic
            // 
            this.btnMusic.Location = new System.Drawing.Point(12, 99);
            this.btnMusic.Name = "btnMusic";
            this.btnMusic.Size = new System.Drawing.Size(212, 23);
            this.btnMusic.TabIndex = 3;
            this.btnMusic.Text = "Create Fake Music";
            this.btnMusic.UseVisualStyleBackColor = true;
            this.btnMusic.Click += new System.EventHandler(this.btnMusic_Click);
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(12, 143);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(317, 10);
            this.progressBar.TabIndex = 4;
            // 
            // sidepanel
            // 
            this.sidepanel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.sidepanel.Controls.Add(this.filestogenerateTextbox);
            this.sidepanel.Controls.Add(this.ftogeneratelable);
            this.sidepanel.Location = new System.Drawing.Point(230, 12);
            this.sidepanel.Name = "sidepanel";
            this.sidepanel.Size = new System.Drawing.Size(99, 59);
            this.sidepanel.TabIndex = 5;
            // 
            // filestogenerateTextbox
            // 
            this.filestogenerateTextbox.Location = new System.Drawing.Point(7, 27);
            this.filestogenerateTextbox.Name = "filestogenerateTextbox";
            this.filestogenerateTextbox.Size = new System.Drawing.Size(83, 20);
            this.filestogenerateTextbox.TabIndex = 1;
            this.filestogenerateTextbox.Text = "50";
            this.filestogenerateTextbox.TextChanged += new System.EventHandler(this.filestogenerateTextbox_TextChanged);
            // 
            // ftogeneratelable
            // 
            this.ftogeneratelable.AutoSize = true;
            this.ftogeneratelable.Location = new System.Drawing.Point(6, 8);
            this.ftogeneratelable.Name = "ftogeneratelable";
            this.ftogeneratelable.Size = new System.Drawing.Size(85, 13);
            this.ftogeneratelable.TabIndex = 0;
            this.ftogeneratelable.Text = "Files to generate";
            // 
            // filesprocessedlabel
            // 
            this.filesprocessedlabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.filesprocessedlabel.AutoSize = true;
            this.filesprocessedlabel.Location = new System.Drawing.Point(12, 127);
            this.filesprocessedlabel.Name = "filesprocessedlabel";
            this.filesprocessedlabel.Size = new System.Drawing.Size(0, 13);
            this.filesprocessedlabel.TabIndex = 6;
            this.filesprocessedlabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // populate_drive
            // 
            this.populate_drive.Location = new System.Drawing.Point(230, 70);
            this.populate_drive.Name = "populate_drive";
            this.populate_drive.Size = new System.Drawing.Size(99, 23);
            this.populate_drive.TabIndex = 7;
            this.populate_drive.Text = "Populate Drive";
            this.populate_drive.UseVisualStyleBackColor = true;
            this.populate_drive.Click += new System.EventHandler(this.populate_drive_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(334, 158);
            this.Controls.Add(this.populate_drive);
            this.Controls.Add(this.filesprocessedlabel);
            this.Controls.Add(this.sidepanel);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.btnMusic);
            this.Controls.Add(this.btnVideos);
            this.Controls.Add(this.btnPictures);
            this.Controls.Add(this.btnDocuments);
            this.Name = "MainForm";
            this.ShowIcon = false;
            this.Text = "FakeFileCreator";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.sidepanel.ResumeLayout(false);
            this.sidepanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnDocuments;
        private System.Windows.Forms.Button btnPictures;
        private System.Windows.Forms.Button btnVideos;
        private System.Windows.Forms.Button btnMusic;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Panel sidepanel;
        private System.Windows.Forms.TextBox filestogenerateTextbox;
        private System.Windows.Forms.Label ftogeneratelable;
        private System.Windows.Forms.Label filesprocessedlabel;
        private System.Windows.Forms.Button populate_drive;
    }
}

