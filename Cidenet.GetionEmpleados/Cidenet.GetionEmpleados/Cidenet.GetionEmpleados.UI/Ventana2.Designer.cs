namespace Cidenet.GetionEmpleados.UI
{
    partial class Ventana2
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
            this.components = new System.ComponentModel.Container();
            this.lblRegitroEdi = new System.Windows.Forms.Label();
            this.lblHoraRegEd = new System.Windows.Forms.Label();
            this.lblFechaRegistro = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.btnAceptar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.txtPrimerA = new System.Windows.Forms.TextBox();
            this.txtPrimerN = new System.Windows.Forms.TextBox();
            this.txtNumeroId = new System.Windows.Forms.TextBox();
            this.lblPrimerN = new System.Windows.Forms.Label();
            this.lblPrimerA = new System.Windows.Forms.Label();
            this.lblOtrosN = new System.Windows.Forms.Label();
            this.lblSegundoA = new System.Windows.Forms.Label();
            this.lblNumeroId = new System.Windows.Forms.Label();
            this.txtOtrosN = new System.Windows.Forms.TextBox();
            this.txtSegundoA = new System.Windows.Forms.TextBox();
            this.cboPais = new System.Windows.Forms.ComboBox();
            this.lblPais = new System.Windows.Forms.Label();
            this.cboTipoId = new System.Windows.Forms.ComboBox();
            this.lblTipoId = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCorreo = new System.Windows.Forms.TextBox();
            this.cboArea = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpFechaIngreso = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRegitroEdi
            // 
            this.lblRegitroEdi.AutoSize = true;
            this.lblRegitroEdi.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRegitroEdi.ForeColor = System.Drawing.Color.Blue;
            this.lblRegitroEdi.Location = new System.Drawing.Point(12, 9);
            this.lblRegitroEdi.Name = "lblRegitroEdi";
            this.lblRegitroEdi.Size = new System.Drawing.Size(200, 30);
            this.lblRegitroEdi.TabIndex = 0;
            this.lblRegitroEdi.Text = "Registrar Empleado";
            // 
            // lblHoraRegEd
            // 
            this.lblHoraRegEd.AutoSize = true;
            this.lblHoraRegEd.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHoraRegEd.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblHoraRegEd.Location = new System.Drawing.Point(351, 19);
            this.lblHoraRegEd.Name = "lblHoraRegEd";
            this.lblHoraRegEd.Size = new System.Drawing.Size(116, 17);
            this.lblHoraRegEd.TabIndex = 25;
            this.lblHoraRegEd.Text = "Fecha de Registro:";
            // 
            // lblFechaRegistro
            // 
            this.lblFechaRegistro.AutoSize = true;
            this.lblFechaRegistro.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFechaRegistro.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblFechaRegistro.Location = new System.Drawing.Point(477, 19);
            this.lblFechaRegistro.Name = "lblFechaRegistro";
            this.lblFechaRegistro.Size = new System.Drawing.Size(56, 17);
            this.lblFechaRegistro.TabIndex = 26;
            this.lblFechaRegistro.Text = "00:00:00";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // btnAceptar
            // 
            this.btnAceptar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAceptar.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnAceptar.Location = new System.Drawing.Point(354, 457);
            this.btnAceptar.Name = "btnAceptar";
            this.btnAceptar.Size = new System.Drawing.Size(108, 29);
            this.btnAceptar.TabIndex = 0;
            this.btnAceptar.Text = "Registrar";
            this.btnAceptar.UseVisualStyleBackColor = true;
            this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelar.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnCancelar.Location = new System.Drawing.Point(499, 457);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(108, 29);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = true;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // txtPrimerA
            // 
            this.txtPrimerA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrimerA.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrimerA.Location = new System.Drawing.Point(11, 117);
            this.txtPrimerA.Name = "txtPrimerA";
            this.txtPrimerA.Size = new System.Drawing.Size(296, 27);
            this.txtPrimerA.TabIndex = 2;
            // 
            // txtPrimerN
            // 
            this.txtPrimerN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPrimerN.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrimerN.Location = new System.Drawing.Point(11, 53);
            this.txtPrimerN.Name = "txtPrimerN";
            this.txtPrimerN.Size = new System.Drawing.Size(296, 27);
            this.txtPrimerN.TabIndex = 0;
            // 
            // txtNumeroId
            // 
            this.txtNumeroId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNumeroId.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNumeroId.Location = new System.Drawing.Point(11, 246);
            this.txtNumeroId.Name = "txtNumeroId";
            this.txtNumeroId.Size = new System.Drawing.Size(296, 27);
            this.txtNumeroId.TabIndex = 6;
            // 
            // lblPrimerN
            // 
            this.lblPrimerN.AutoSize = true;
            this.lblPrimerN.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrimerN.Location = new System.Drawing.Point(7, 33);
            this.lblPrimerN.Name = "lblPrimerN";
            this.lblPrimerN.Size = new System.Drawing.Size(99, 17);
            this.lblPrimerN.TabIndex = 8;
            this.lblPrimerN.Text = "Primer Nombre";
            // 
            // lblPrimerA
            // 
            this.lblPrimerA.AutoSize = true;
            this.lblPrimerA.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrimerA.Location = new System.Drawing.Point(7, 97);
            this.lblPrimerA.Name = "lblPrimerA";
            this.lblPrimerA.Size = new System.Drawing.Size(98, 17);
            this.lblPrimerA.TabIndex = 9;
            this.lblPrimerA.Text = "Primer Apellido";
            // 
            // lblOtrosN
            // 
            this.lblOtrosN.AutoSize = true;
            this.lblOtrosN.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOtrosN.Location = new System.Drawing.Point(319, 33);
            this.lblOtrosN.Name = "lblOtrosN";
            this.lblOtrosN.Size = new System.Drawing.Size(100, 17);
            this.lblOtrosN.TabIndex = 10;
            this.lblOtrosN.Text = "Otros Nombres";
            // 
            // lblSegundoA
            // 
            this.lblSegundoA.AutoSize = true;
            this.lblSegundoA.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSegundoA.Location = new System.Drawing.Point(319, 98);
            this.lblSegundoA.Name = "lblSegundoA";
            this.lblSegundoA.Size = new System.Drawing.Size(112, 17);
            this.lblSegundoA.TabIndex = 11;
            this.lblSegundoA.Text = "Segundo Apellido";
            // 
            // lblNumeroId
            // 
            this.lblNumeroId.AutoSize = true;
            this.lblNumeroId.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNumeroId.Location = new System.Drawing.Point(8, 226);
            this.lblNumeroId.Name = "lblNumeroId";
            this.lblNumeroId.Size = new System.Drawing.Size(155, 17);
            this.lblNumeroId.TabIndex = 12;
            this.lblNumeroId.Text = "Numero de Identificación";
            // 
            // txtOtrosN
            // 
            this.txtOtrosN.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOtrosN.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtOtrosN.Location = new System.Drawing.Point(322, 53);
            this.txtOtrosN.Name = "txtOtrosN";
            this.txtOtrosN.Size = new System.Drawing.Size(296, 27);
            this.txtOtrosN.TabIndex = 1;
            // 
            // txtSegundoA
            // 
            this.txtSegundoA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSegundoA.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSegundoA.Location = new System.Drawing.Point(322, 118);
            this.txtSegundoA.Name = "txtSegundoA";
            this.txtSegundoA.Size = new System.Drawing.Size(296, 27);
            this.txtSegundoA.TabIndex = 3;
            // 
            // cboPais
            // 
            this.cboPais.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPais.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPais.FormattingEnabled = true;
            this.cboPais.Location = new System.Drawing.Point(322, 183);
            this.cboPais.Name = "cboPais";
            this.cboPais.Size = new System.Drawing.Size(296, 28);
            this.cboPais.TabIndex = 5;
            this.cboPais.SelectedIndexChanged += new System.EventHandler(this.cboPais_SelectedIndexChanged);
            // 
            // lblPais
            // 
            this.lblPais.AutoSize = true;
            this.lblPais.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPais.Location = new System.Drawing.Point(319, 161);
            this.lblPais.Name = "lblPais";
            this.lblPais.Size = new System.Drawing.Size(101, 17);
            this.lblPais.TabIndex = 16;
            this.lblPais.Text = "Pais del Empleo";
            // 
            // cboTipoId
            // 
            this.cboTipoId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipoId.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboTipoId.FormattingEnabled = true;
            this.cboTipoId.Location = new System.Drawing.Point(11, 181);
            this.cboTipoId.Name = "cboTipoId";
            this.cboTipoId.Size = new System.Drawing.Size(296, 28);
            this.cboTipoId.TabIndex = 4;
            // 
            // lblTipoId
            // 
            this.lblTipoId.AutoSize = true;
            this.lblTipoId.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipoId.Location = new System.Drawing.Point(8, 161);
            this.lblTipoId.Name = "lblTipoId";
            this.lblTipoId.Size = new System.Drawing.Size(133, 17);
            this.lblTipoId.TabIndex = 19;
            this.lblTipoId.Text = "Tipo de Identificación";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(8, 290);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(117, 17);
            this.label2.TabIndex = 17;
            this.label2.Text = "Correo Electrónico";
            // 
            // txtCorreo
            // 
            this.txtCorreo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCorreo.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCorreo.Location = new System.Drawing.Point(10, 310);
            this.txtCorreo.Name = "txtCorreo";
            this.txtCorreo.ReadOnly = true;
            this.txtCorreo.Size = new System.Drawing.Size(296, 27);
            this.txtCorreo.TabIndex = 8;
            // 
            // cboArea
            // 
            this.cboArea.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboArea.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboArea.FormattingEnabled = true;
            this.cboArea.Location = new System.Drawing.Point(322, 249);
            this.cboArea.Name = "cboArea";
            this.cboArea.Size = new System.Drawing.Size(296, 28);
            this.cboArea.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(319, 226);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 17);
            this.label1.TabIndex = 22;
            this.label1.Text = "Área";
            // 
            // dtpFechaIngreso
            // 
            this.dtpFechaIngreso.CalendarFont = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFechaIngreso.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFechaIngreso.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFechaIngreso.Location = new System.Drawing.Point(423, 317);
            this.dtpFechaIngreso.Name = "dtpFechaIngreso";
            this.dtpFechaIngreso.Size = new System.Drawing.Size(109, 25);
            this.dtpFechaIngreso.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(420, 297);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(108, 17);
            this.label3.TabIndex = 24;
            this.label3.Text = "Fecha de Ingreso";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.dtpFechaIngreso);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.cboArea);
            this.panel1.Controls.Add(this.txtCorreo);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lblTipoId);
            this.panel1.Controls.Add(this.cboTipoId);
            this.panel1.Controls.Add(this.lblPais);
            this.panel1.Controls.Add(this.cboPais);
            this.panel1.Controls.Add(this.txtSegundoA);
            this.panel1.Controls.Add(this.txtOtrosN);
            this.panel1.Controls.Add(this.lblNumeroId);
            this.panel1.Controls.Add(this.lblSegundoA);
            this.panel1.Controls.Add(this.lblOtrosN);
            this.panel1.Controls.Add(this.lblPrimerA);
            this.panel1.Controls.Add(this.lblPrimerN);
            this.panel1.Controls.Add(this.txtNumeroId);
            this.panel1.Controls.Add(this.txtPrimerN);
            this.panel1.Controls.Add(this.txtPrimerA);
            this.panel1.Location = new System.Drawing.Point(1, 55);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(630, 382);
            this.panel1.TabIndex = 1;
            // 
            // Ventana2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Lavender;
            this.ClientSize = new System.Drawing.Size(631, 498);
            this.Controls.Add(this.btnCancelar);
            this.Controls.Add(this.btnAceptar);
            this.Controls.Add(this.lblFechaRegistro);
            this.Controls.Add(this.lblHoraRegEd);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblRegitroEdi);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "Ventana2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cidenet S.A.S";
            this.Load += new System.EventHandler(this.Ventana2_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRegitroEdi;
        private System.Windows.Forms.Label lblHoraRegEd;
        private System.Windows.Forms.Label lblFechaRegistro;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnAceptar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.TextBox txtPrimerA;
        private System.Windows.Forms.TextBox txtPrimerN;
        private System.Windows.Forms.TextBox txtNumeroId;
        private System.Windows.Forms.Label lblPrimerN;
        private System.Windows.Forms.Label lblPrimerA;
        private System.Windows.Forms.Label lblOtrosN;
        private System.Windows.Forms.Label lblSegundoA;
        private System.Windows.Forms.Label lblNumeroId;
        private System.Windows.Forms.TextBox txtOtrosN;
        private System.Windows.Forms.TextBox txtSegundoA;
        private System.Windows.Forms.ComboBox cboPais;
        private System.Windows.Forms.Label lblPais;
        private System.Windows.Forms.ComboBox cboTipoId;
        private System.Windows.Forms.Label lblTipoId;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.ComboBox cboArea;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpFechaIngreso;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
    }
}