namespace GesProDiseño.Forms.Clientes
{
    partial class FrmClientes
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmClientes));
            this.SpClientes = new System.Windows.Forms.SplitContainer();
            this.netBarControl1 = new NetBarControl.NetBarControl();
            this.NbGroupClientes = new NetBarControl.NetBarGroup();
            this.NbCrearClientes = new NetBarControl.NetBarItem();
            this.NbConsultaCliente = new NetBarControl.NetBarItem();
            this.NbContacto = new NetBarControl.NetBarItem();
            this.NbConsultaContactos = new NetBarControl.NetBarItem();
            ((System.ComponentModel.ISupportInitialize)(this.SpClientes)).BeginInit();
            this.SpClientes.Panel1.SuspendLayout();
            this.SpClientes.SuspendLayout();
            this.SuspendLayout();
            // 
            // SpClientes
            // 
            this.SpClientes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.SpClientes.Location = new System.Drawing.Point(0, 0);
            this.SpClientes.Name = "SpClientes";
            // 
            // SpClientes.Panel1
            // 
            this.SpClientes.Panel1.Controls.Add(this.netBarControl1);
            // 
            // SpClientes.Panel2
            // 
            this.SpClientes.Panel2.BackgroundImage = global::GesProDiseño.Properties.Resources.LoginImage;
            this.SpClientes.Size = new System.Drawing.Size(915, 466);
            this.SpClientes.SplitterDistance = 224;
            this.SpClientes.TabIndex = 0;
            // 
            // netBarControl1
            // 
            this.netBarControl1.ActiveGroup = this.NbGroupClientes;
            this.netBarControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.netBarControl1.Groups.AddRange(new NetBarControl.NetBarGroup[] {
            this.NbGroupClientes});
            this.netBarControl1.ItemsBackground.BackColor = System.Drawing.Color.Empty;
            this.netBarControl1.ItemsBackground.BackColor2 = System.Drawing.Color.Empty;
            this.netBarControl1.Location = new System.Drawing.Point(0, 0);
            this.netBarControl1.Name = "netBarControl1";
            this.netBarControl1.ShowExpandButton = false;
            this.netBarControl1.ShowOverflowPanel = false;
            this.netBarControl1.ShowVerticalSplitter = false;
            this.netBarControl1.Size = new System.Drawing.Size(224, 466);
            this.netBarControl1.TabIndex = 0;
            this.netBarControl1.Text = "Control Proyectos";
            this.netBarControl1.Click += new System.EventHandler(this.netBarControl1_Click);
            // 
            // NbGroupClientes
            // 
            this.NbGroupClientes.Items.AddRange(new NetBarControl.NetBarItem[] {
            this.NbCrearClientes,
            this.NbConsultaCliente,
            this.NbContacto,
            this.NbConsultaContactos});
            this.NbGroupClientes.Name = "NbGroupClientes";
            this.NbGroupClientes.SmallImage = global::GesProDiseño.Properties.Resources.client_account_template;
            this.NbGroupClientes.Text = "Clientes";
            // 
            // NbCrearClientes
            // 
            this.NbCrearClientes.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbCrearClientes.ForeColor = System.Drawing.Color.DimGray;
            this.NbCrearClientes.Name = "NbCrearClientes";
            this.NbCrearClientes.SmallImage = global::GesProDiseño.Properties.Resources.client_account_template;
            this.NbCrearClientes.Text = "Crear Clientes";
            this.NbCrearClientes.ItemClick += new System.EventHandler(this.NbCrearClientes_ItemClick);
            // 
            // NbConsultaCliente
            // 
            this.NbConsultaCliente.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbConsultaCliente.ForeColor = System.Drawing.Color.DimGray;
            this.NbConsultaCliente.Name = "NbConsultaCliente";
            this.NbConsultaCliente.SmallImage = global::GesProDiseño.Properties.Resources.folder_user;
            this.NbConsultaCliente.Text = "Consultar Clientes";
            this.NbConsultaCliente.ItemClick += new System.EventHandler(this.NbConsultaCliente_ItemClick);
            // 
            // NbContacto
            // 
            this.NbContacto.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbContacto.ForeColor = System.Drawing.Color.DimGray;
            this.NbContacto.Name = "NbContacto";
            this.NbContacto.SmallImage = global::GesProDiseño.Properties.Resources.user_add;
            this.NbContacto.Text = "Contacto";
            this.NbContacto.ItemClick += new System.EventHandler(this.NbContacto_ItemClick);
            // 
            // NbConsultaContactos
            // 
            this.NbConsultaContactos.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NbConsultaContactos.ForeColor = System.Drawing.Color.DimGray;
            this.NbConsultaContactos.Name = "NbConsultaContactos";
            this.NbConsultaContactos.SmallImage = global::GesProDiseño.Properties.Resources.find;
            this.NbConsultaContactos.Text = "Consultar Contactos";
            this.NbConsultaContactos.ItemClick += new System.EventHandler(this.NbConsultaContactos_ItemClick);
            // 
            // FrmClientes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(915, 466);
            this.Controls.Add(this.SpClientes);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmClientes";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Administración Proyectos";
            this.SpClientes.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.SpClientes)).EndInit();
            this.SpClientes.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer SpClientes;
        private NetBarControl.NetBarControl netBarControl1;
        private NetBarControl.NetBarGroup NbGroupClientes;
        private NetBarControl.NetBarItem NbCrearClientes;
        private NetBarControl.NetBarItem NbConsultaCliente;
        private NetBarControl.NetBarItem NbContacto;
        private NetBarControl.NetBarItem NbConsultaContactos;
    }
}