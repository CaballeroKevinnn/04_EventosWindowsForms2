namespace EventosWindowsForms2
{
    partial class FormPrincipal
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

        #region Código generado por el Diseñador de Windows Forms

       
        private void InitializeComponent()
        {
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.txtSoloDigitos = new System.Windows.Forms.TextBox();
            this.pnlDragDrop = new System.Windows.Forms.Panel();
            this.lblDragInfo = new System.Windows.Forms.Label();
            this.btnIniciarTimer = new System.Windows.Forms.Button();
            this.lblContador = new System.Windows.Forms.Label();
            this.pnlDragDrop.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblEstado
            // 
            this.lblEstado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblEstado.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.lblEstado.ForeColor = System.Drawing.Color.Red;
            this.lblEstado.Location = new System.Drawing.Point(20, 20);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(200, 30);
            this.lblEstado.TabIndex = 0;
            this.lblEstado.Text = "Estado: Inactivo";
            this.lblEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Location = new System.Drawing.Point(20, 50);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(103, 13);
            this.lblInfo.TabIndex = 1;
            this.lblInfo.Text = "Solo permite dígitos:";
            // 
            // txtSoloDigitos
            // 
            this.txtSoloDigitos.Font = new System.Drawing.Font("Arial", 10F);
            this.txtSoloDigitos.Location = new System.Drawing.Point(20, 70);
            this.txtSoloDigitos.Name = "txtSoloDigitos";
            this.txtSoloDigitos.Size = new System.Drawing.Size(200, 23);
            this.txtSoloDigitos.TabIndex = 2;
            // 
            // pnlDragDrop
            // 
            this.pnlDragDrop.AllowDrop = true;
            this.pnlDragDrop.BackColor = System.Drawing.Color.LightGray;
            this.pnlDragDrop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDragDrop.Controls.Add(this.lblDragInfo);
            this.pnlDragDrop.Location = new System.Drawing.Point(20, 120);
            this.pnlDragDrop.Name = "pnlDragDrop";
            this.pnlDragDrop.Size = new System.Drawing.Size(300, 200);
            this.pnlDragDrop.TabIndex = 3;
            // 
            // lblDragInfo
            // 
            this.lblDragInfo.AutoSize = true;
            this.lblDragInfo.BackColor = System.Drawing.Color.Transparent;
            this.lblDragInfo.Location = new System.Drawing.Point(70, 90);
            this.lblDragInfo.Name = "lblDragInfo";
            this.lblDragInfo.Size = new System.Drawing.Size(126, 13);
            this.lblDragInfo.TabIndex = 0;
            this.lblDragInfo.Text = "Arrastra una imagen aquí";
            // 
            // btnIniciarTimer
            // 
            this.btnIniciarTimer.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.btnIniciarTimer.Location = new System.Drawing.Point(20, 340);
            this.btnIniciarTimer.Name = "btnIniciarTimer";
            this.btnIniciarTimer.Size = new System.Drawing.Size(120, 40);
            this.btnIniciarTimer.TabIndex = 4;
            this.btnIniciarTimer.Text = "Iniciar Timer";
            this.btnIniciarTimer.UseVisualStyleBackColor = true;
            // 
            // lblContador
            // 
            this.lblContador.Font = new System.Drawing.Font("Arial", 11F);
            this.lblContador.Location = new System.Drawing.Point(160, 345);
            this.lblContador.Name = "lblContador";
            this.lblContador.Size = new System.Drawing.Size(150, 30);
            this.lblContador.TabIndex = 5;
            this.lblContador.Text = "Tiempo: 0s";
            this.lblContador.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(360, 400);
            this.Controls.Add(this.lblContador);
            this.Controls.Add(this.btnIniciarTimer);
            this.Controls.Add(this.pnlDragDrop);
            this.Controls.Add(this.txtSoloDigitos);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.lblEstado);
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Eventos en Windows Forms";
            this.pnlDragDrop.ResumeLayout(false);
            this.pnlDragDrop.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.TextBox txtSoloDigitos;
        private System.Windows.Forms.Panel pnlDragDrop;
        private System.Windows.Forms.Label lblDragInfo;
        private System.Windows.Forms.Button btnIniciarTimer;
        private System.Windows.Forms.Label lblContador;
    }
}
