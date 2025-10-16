namespace Mdi
{
    partial class MenuUsuario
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
            grup_altas = new GroupBox();
            btn_guardar = new Button();
            txt_direccion = new TextBox();
            lbl_direccion = new Label();
            txt_apellido = new TextBox();
            txt_nombre = new TextBox();
            lbl_apellido = new Label();
            lbl_nombre = new Label();
            lbl_mostrar_lista = new Label();
            grup_altas.SuspendLayout();
            SuspendLayout();
            // 
            // grup_altas
            // 
            grup_altas.Controls.Add(btn_guardar);
            grup_altas.Controls.Add(txt_direccion);
            grup_altas.Controls.Add(lbl_direccion);
            grup_altas.Controls.Add(txt_apellido);
            grup_altas.Controls.Add(txt_nombre);
            grup_altas.Controls.Add(lbl_apellido);
            grup_altas.Controls.Add(lbl_nombre);
            grup_altas.Location = new Point(12, 12);
            grup_altas.Name = "grup_altas";
            grup_altas.Size = new Size(430, 194);
            grup_altas.TabIndex = 0;
            grup_altas.TabStop = false;
            grup_altas.Text = "Altas De Clientes";
            // 
            // btn_guardar
            // 
            btn_guardar.Location = new Point(335, 157);
            btn_guardar.Name = "btn_guardar";
            btn_guardar.Size = new Size(75, 23);
            btn_guardar.TabIndex = 6;
            btn_guardar.Text = "Guardar";
            btn_guardar.UseVisualStyleBackColor = true;
            btn_guardar.Click += btn_guardar_Click;
            // 
            // txt_direccion
            // 
            txt_direccion.BackColor = Color.Lime;
            txt_direccion.Location = new Point(94, 113);
            txt_direccion.Name = "txt_direccion";
            txt_direccion.Size = new Size(100, 23);
            txt_direccion.TabIndex = 5;
            // 
            // lbl_direccion
            // 
            lbl_direccion.AutoSize = true;
            lbl_direccion.Location = new Point(16, 121);
            lbl_direccion.Name = "lbl_direccion";
            lbl_direccion.Size = new Size(57, 15);
            lbl_direccion.TabIndex = 4;
            lbl_direccion.Text = "Direccion";
            // 
            // txt_apellido
            // 
            txt_apellido.BackColor = Color.Lime;
            txt_apellido.Location = new Point(94, 68);
            txt_apellido.Name = "txt_apellido";
            txt_apellido.Size = new Size(100, 23);
            txt_apellido.TabIndex = 3;
            // 
            // txt_nombre
            // 
            txt_nombre.BackColor = Color.Lime;
            txt_nombre.Location = new Point(94, 31);
            txt_nombre.Name = "txt_nombre";
            txt_nombre.Size = new Size(100, 23);
            txt_nombre.TabIndex = 2;
            // 
            // lbl_apellido
            // 
            lbl_apellido.AutoSize = true;
            lbl_apellido.Location = new Point(16, 76);
            lbl_apellido.Name = "lbl_apellido";
            lbl_apellido.Size = new Size(56, 15);
            lbl_apellido.TabIndex = 1;
            lbl_apellido.Text = "Apellidos";
            // 
            // lbl_nombre
            // 
            lbl_nombre.AutoSize = true;
            lbl_nombre.Location = new Point(16, 31);
            lbl_nombre.Name = "lbl_nombre";
            lbl_nombre.Size = new Size(51, 15);
            lbl_nombre.TabIndex = 0;
            lbl_nombre.Text = "Nombre";
            // 
            // lbl_mostrar_lista
            // 
            lbl_mostrar_lista.BackColor = Color.Lime;
            lbl_mostrar_lista.Location = new Point(51, 258);
            lbl_mostrar_lista.Name = "lbl_mostrar_lista";
            lbl_mostrar_lista.Size = new Size(279, 107);
            lbl_mostrar_lista.TabIndex = 1;
            // 
            // MenuUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(670, 428);
            Controls.Add(lbl_mostrar_lista);
            Controls.Add(grup_altas);
            Name = "MenuUsuario";
            Text = "MenuUsuario";
            grup_altas.ResumeLayout(false);
            grup_altas.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grup_altas;
        private Label lbl_apellido;
        private Label lbl_nombre;
        private Label lbl_direccion;
        private TextBox txt_apellido;
        private TextBox txt_nombre;
        private Button btn_guardar;
        private TextBox txt_direccion;
        private Label lbl_mostrar_lista;
    }
}