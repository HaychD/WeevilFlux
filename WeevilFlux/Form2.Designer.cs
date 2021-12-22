
namespace WeevilFlux
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.weevilObj = new AxShockwaveFlashObjects.AxShockwaveFlash();
            ((System.ComponentModel.ISupportInitialize)(this.weevilObj)).BeginInit();
            this.SuspendLayout();
            // 
            // weevilObj
            // 
            this.weevilObj.Dock = System.Windows.Forms.DockStyle.Fill;
            this.weevilObj.Enabled = true;
            this.weevilObj.Location = new System.Drawing.Point(0, 0);
            this.weevilObj.Name = "weevilObj";
            this.weevilObj.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("weevilObj.OcxState")));
            this.weevilObj.Size = new System.Drawing.Size(913, 524);
            this.weevilObj.TabIndex = 1;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(913, 524);
            this.Controls.Add(this.weevilObj);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(929, 563);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(929, 563);
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WeevilFlux | Full Preview";
            this.Shown += new System.EventHandler(this.Form2_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.weevilObj)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private AxShockwaveFlashObjects.AxShockwaveFlash weevilObj;
    }
}