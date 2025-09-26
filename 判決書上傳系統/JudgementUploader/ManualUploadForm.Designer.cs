namespace JudgementUploader
{
    partial class ManualUploadForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.GroupBox fileGroup;
        private System.Windows.Forms.TableLayoutPanel fileLayout;
        private System.Windows.Forms.Button btnSelectFiles;
        private System.Windows.Forms.ListBox lstSelectedFiles;

        private System.Windows.Forms.FlowLayoutPanel actionLayout;
        private System.Windows.Forms.Button btnUpload;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblCounts;

        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblStatus; // ✅ 新增狀態顯示 Label

        private System.Windows.Forms.GroupBox errorGroup;
        private System.Windows.Forms.TextBox txtErrorLog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.fileGroup = new System.Windows.Forms.GroupBox();
            this.fileLayout = new System.Windows.Forms.TableLayoutPanel();
            this.btnSelectFiles = new System.Windows.Forms.Button();
            this.lstSelectedFiles = new System.Windows.Forms.ListBox();

            this.actionLayout = new System.Windows.Forms.FlowLayoutPanel();
            this.btnUpload = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblCounts = new System.Windows.Forms.Label();

            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label(); // ✅ 初始化 lblStatus

            this.errorGroup = new System.Windows.Forms.GroupBox();
            this.txtErrorLog = new System.Windows.Forms.TextBox();

            // Suspend layout
            this.SuspendLayout();
            this.mainLayout.SuspendLayout();
            this.fileGroup.SuspendLayout();
            this.fileLayout.SuspendLayout();
            this.actionLayout.SuspendLayout();
            this.errorGroup.SuspendLayout();

            // Form
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ClientSize = new System.Drawing.Size(900, 650);
            this.MinimumSize = new System.Drawing.Size(800, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "JudgementUploader（批次進度＋即時錯誤＋可中斷）";

            // mainLayout
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Padding = new System.Windows.Forms.Padding(10);
            this.mainLayout.ColumnCount = 1;
            this.mainLayout.RowCount = 5; // ✅ 原本是 4，因為多加一行 lblStatus
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 200F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F)); // ✅ lblStatus 高度
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // fileGroup
            this.fileGroup.Text = "選擇上傳檔案";
            this.fileGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fileGroup.Padding = new System.Windows.Forms.Padding(10);

            // fileLayout
            this.fileLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.fileLayout.ColumnCount = 2;
            this.fileLayout.RowCount = 1;
            this.fileLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160F));
            this.fileLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.fileLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // btnSelectFiles
            this.btnSelectFiles.Text = "選擇檔案";
            this.btnSelectFiles.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSelectFiles.Height = 40;
            this.btnSelectFiles.Margin = new System.Windows.Forms.Padding(5);

            // lstSelectedFiles
            this.lstSelectedFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstSelectedFiles.Margin = new System.Windows.Forms.Padding(5);
            this.lstSelectedFiles.HorizontalScrollbar = true;

            this.fileLayout.Controls.Add(this.btnSelectFiles, 0, 0);
            this.fileLayout.Controls.Add(this.lstSelectedFiles, 1, 0);
            this.fileGroup.Controls.Add(this.fileLayout);
            this.mainLayout.Controls.Add(this.fileGroup, 0, 0);

            // actionLayout
            this.actionLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actionLayout.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.actionLayout.WrapContents = false;
            this.actionLayout.Padding = new System.Windows.Forms.Padding(10);
            this.actionLayout.AutoScroll = true;

            // btnUpload
            this.btnUpload.Text = "開始上傳";
            this.btnUpload.Width = 140;
            this.btnUpload.Height = 38;
            this.btnUpload.Margin = new System.Windows.Forms.Padding(5);

            // btnCancel
            this.btnCancel.Text = "停止";
            this.btnCancel.Width = 100;
            this.btnCancel.Height = 38;
            this.btnCancel.Margin = new System.Windows.Forms.Padding(5);
            this.btnCancel.Enabled = false;

            // lblResult
            this.lblResult.Text = "尚未開始上傳";
            this.lblResult.AutoSize = true;
            this.lblResult.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblResult.Margin = new System.Windows.Forms.Padding(15, 10, 0, 0);

            // lblCounts
            this.lblCounts.Text = "0 / 0";
            this.lblCounts.AutoSize = true;
            this.lblCounts.ForeColor = System.Drawing.Color.DimGray;
            this.lblCounts.Margin = new System.Windows.Forms.Padding(15, 10, 0, 0);

            this.actionLayout.Controls.Add(this.btnUpload);
            this.actionLayout.Controls.Add(this.btnCancel);
            this.actionLayout.Controls.Add(this.lblResult);
            this.actionLayout.Controls.Add(this.lblCounts);
            this.mainLayout.Controls.Add(this.actionLayout, 0, 1);

            // progressBar
            this.progressBar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBar.Minimum = 0;
            this.progressBar.Maximum = 100;
            this.progressBar.Value = 0;
            this.progressBar.Margin = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.mainLayout.Controls.Add(this.progressBar, 0, 2);

            // lblStatus
            this.lblStatus.Text = "";
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblStatus.Margin = new System.Windows.Forms.Padding(15, 5, 0, 0);
            this.mainLayout.Controls.Add(this.lblStatus, 0, 3); // ✅ 放在 progressBar 下方

            // errorGroup
            this.errorGroup.Text = "錯誤訊息（即時顯示）";
            this.errorGroup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.errorGroup.Padding = new System.Windows.Forms.Padding(10);

            // txtErrorLog
            this.txtErrorLog.Multiline = true;
            this.txtErrorLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtErrorLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtErrorLog.ReadOnly = true;
            this.txtErrorLog.BackColor = System.Drawing.Color.White;
            this.txtErrorLog.Font = new System.Drawing.Font("Consolas", 10F);

            this.errorGroup.Controls.Add(this.txtErrorLog);
            this.mainLayout.Controls.Add(this.errorGroup, 0, 4);

            // add mainLayout to Form
            this.Controls.Add(this.mainLayout);

            // Resume layouts
            this.errorGroup.ResumeLayout(false);
            this.actionLayout.ResumeLayout(false);
            this.actionLayout.PerformLayout();
            this.fileLayout.ResumeLayout(false);
            this.fileGroup.ResumeLayout(false);
            this.mainLayout.ResumeLayout(false);
            this.mainLayout.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}