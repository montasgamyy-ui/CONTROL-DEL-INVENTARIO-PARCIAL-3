
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ControlInventario
{
    partial class Form1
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

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            IbICodigo = new Label();
            lbICosto = new Label();
            lbIMovimiento = new Label();
            txtCodigo = new TextBox();
            txtCosto = new TextBox();
            txtMovimiento = new TextBox();
            lbIProducto = new Label();
            lbIExistencia = new Label();
            txtProducto = new TextBox();
            txtExistencia = new TextBox();
            lbIMinimo = new Label();
            txtMinimo = new TextBox();
            rbEntrada = new RadioButton();
            rbSalida = new RadioButton();
            lblExistenciaActual = new Label();
            btnRegistrar = new Button();
            btnAplicar = new Button();
            btnNuevoProducto = new Button();
            btnSalir = new Button();
            lblTitulo = new Label();
            textBox1 = new TextBox();
            lblValorInventario = new Label();
            textBox2 = new TextBox();
            errorProvider1 = new ErrorProvider(components);

            SuspendLayout();

            // CODIGO
            IbICodigo.AutoSize = true;
            IbICodigo.Location = new Point(35, 80);
            IbICodigo.Name = "IbICodigo";
            IbICodigo.Size = new Size(61, 20);
            IbICodigo.Text = "Codigo:";

            txtCodigo.Location = new Point(141, 77);
            txtCodigo.Name = "txtCodigo";
            txtCodigo.Size = new Size(152, 27);
            txtCodigo.TabIndex = 0;

            // COSTO
            lbICosto.AutoSize = true;
            lbICosto.Location = new Point(46, 146);
            lbICosto.Name = "lbICosto";
            lbICosto.Size = new Size(50, 20);
            lbICosto.Text = "Costo:";

            txtCosto.Location = new Point(141, 146);
            txtCosto.Name = "txtCosto";
            txtCosto.Size = new Size(158, 27);
            txtCosto.TabIndex = 1;

            // MOVIMIENTO
            lbIMovimiento.AutoSize = true;
            lbIMovimiento.Location = new Point(34, 229);
            lbIMovimiento.Name = "lbIMovimiento";
            lbIMovimiento.Size = new Size(92, 20);
            lbIMovimiento.Text = "Movimiento:";

            txtMovimiento.Location = new Point(141, 222);
            txtMovimiento.Name = "txtMovimiento";
            txtMovimiento.Size = new Size(125, 27);
            txtMovimiento.TabIndex = 2;

            // PRODUCTO
            lbIProducto.AutoSize = true;
            lbIProducto.Location = new Point(333, 80);
            lbIProducto.Name = "lbIProducto";
            lbIProducto.Size = new Size(72, 20);
            lbIProducto.Text = "Producto:";

            txtProducto.Location = new Point(426, 80);
            txtProducto.Name = "txtProducto";
            txtProducto.Size = new Size(215, 27);
            txtProducto.TabIndex = 3;

            // EXISTENCIA
            lbIExistencia.AutoSize = true;
            lbIExistencia.Location = new Point(333, 153);
            lbIExistencia.Name = "lbIExistencia";
            lbIExistencia.Size = new Size(77, 20);
            lbIExistencia.Text = "Existencia:";

            txtExistencia.Location = new Point(435, 150);
            txtExistencia.Name = "txtExistencia";
            txtExistencia.Size = new Size(125, 27);
            txtExistencia.TabIndex = 4;

            // MINIMO
            lbIMinimo.AutoSize = true;
            lbIMinimo.Location = new Point(602, 157);
            lbIMinimo.Name = "lbIMinimo";
            lbIMinimo.Size = new Size(63, 20);
            lbIMinimo.Text = "Minimo:";

            txtMinimo.Location = new Point(690, 157);
            txtMinimo.Name = "txtMinimo";
            txtMinimo.Size = new Size(125, 27);
            txtMinimo.TabIndex = 5;

            // ENTRADA
            rbEntrada.AutoSize = true;
            rbEntrada.Location = new Point(300, 225);
            rbEntrada.Name = "rbEntrada";
            rbEntrada.Size = new Size(81, 24);
            rbEntrada.TabIndex = 6;
            rbEntrada.Text = "Entrada";
            rbEntrada.UseVisualStyleBackColor = true;

            // SALIDA
            rbSalida.AutoSize = true;
            rbSalida.Location = new Point(455, 225);
            rbSalida.Name = "rbSalida";
            rbSalida.Size = new Size(71, 24);
            rbSalida.TabIndex = 7;
            rbSalida.Text = "Salida";
            rbSalida.UseVisualStyleBackColor = true;

            // EXISTENCIA ACTUAL
            lblExistenciaActual.AutoSize = true;
            lblExistenciaActual.Location = new Point(35, 323);
            lblExistenciaActual.Name = "lblExistenciaActual";
            lblExistenciaActual.Size = new Size(121, 20);
            lblExistenciaActual.Text = "Existencia actual: 0";

            // BOTON REGISTRAR
            btnRegistrar.Location = new Point(48, 404);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(141, 43);
            btnRegistrar.TabIndex = 8;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;

            // BOTON APLICAR
            btnAplicar.Location = new Point(243, 404);
            btnAplicar.Name = "btnAplicar";
            btnAplicar.Size = new Size(140, 43);
            btnAplicar.TabIndex = 9;
            btnAplicar.Text = "Aplicar";
            btnAplicar.UseVisualStyleBackColor = true;

            // BOTON NUEVO PRODUCTO
            btnNuevoProducto.Location = new Point(426, 404);
            btnNuevoProducto.Name = "btnNuevoProducto";
            btnNuevoProducto.Size = new Size(134, 43);
            btnNuevoProducto.TabIndex = 10;
            btnNuevoProducto.Text = "Nuevo producto";
            btnNuevoProducto.UseVisualStyleBackColor = true;

            // BOTON SALIR
            btnSalir.Location = new Point(690, 405);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(125, 42);
            btnSalir.TabIndex = 11;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;

            // TITULO
            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(69, 23);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(247, 20);
            lblTitulo.Text = "Almacen La Economica - Inventario";

            // TEXTBOX ORIGINAL 1
            textBox1.Location = new Point(183, 323);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(110, 27);
            textBox1.TabIndex = 12;

            // VALOR INVENTARIO
            lblValorInventario.AutoSize = true;
            lblValorInventario.Location = new Point(333, 326);
            lblValorInventario.Name = "lblValorInventario";
            lblValorInventario.Size = new Size(141, 20);
            lblValorInventario.Text = "Valor del inventario: RD$0.00";

            // TEXTBOX ORIGINAL 2
            textBox2.Location = new Point(496, 326);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(159, 27);
            textBox2.TabIndex = 13;

            // ERROR PROVIDER
            errorProvider1.ContainerControl = this;

            // FORMULARIO
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(874, 612);

            Controls.Add(textBox2);
            Controls.Add(lblValorInventario);
            Controls.Add(textBox1);
            Controls.Add(lblTitulo);
            Controls.Add(btnSalir);
            Controls.Add(btnNuevoProducto);
            Controls.Add(btnAplicar);
            Controls.Add(btnRegistrar);
            Controls.Add(lblExistenciaActual);
            Controls.Add(rbSalida);
            Controls.Add(rbEntrada);
            Controls.Add(txtMinimo);
            Controls.Add(lbIMinimo);
            Controls.Add(txtExistencia);
            Controls.Add(txtProducto);
            Controls.Add(lbIExistencia);
            Controls.Add(lbIProducto);
            Controls.Add(txtMovimiento);
            Controls.Add(txtCosto);
            Controls.Add(txtCodigo);
            Controls.Add(lbIMovimiento);
            Controls.Add(lbICosto);
            Controls.Add(IbICodigo);

            Name = "Form1";
            Text = "Almacen La Economica - Inventario";
            StartPosition = FormStartPosition.CenterScreen;

            ResumeLayout(false);
            PerformLayout();
        }

        private Label IbICodigo;
        private Label lbICosto;
        private Label lbIMovimiento;

        private TextBox txtCodigo;
        private TextBox txtCosto;
        private TextBox txtMovimiento;

        private Label lbIProducto;
        private Label lbIExistencia;

        private TextBox txtProducto;
        private TextBox txtExistencia;

        private Label lbIMinimo;
        private TextBox txtMinimo;

        private RadioButton rbEntrada;
        private RadioButton rbSalida;

        private Label lblExistenciaActual;

        private Button btnRegistrar;
        private Button btnAplicar;
        private Button btnNuevoProducto;
        private Button btnSalir;

        private Label lblTitulo;
        private TextBox textBox1;

        private Label lblValorInventario;
        private TextBox textBox2;

        private ErrorProvider errorProvider1;
    }
}
