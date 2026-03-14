// ══════════════════════════════════════════════════════════════════
//  TiendaApp 
// ══════════════════════════════════════════════════════════════════

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace TiendaApp
{

    public class Cliente
    {
        public int    ClienteID { get; set; }
        public string Nombre    { get; set; }
        public string Apellido  { get; set; }
        public string Telefono  { get; set; }
    }

    public class Categoria
    {
        public int    CategoriaID { get; set; }
        public string Nombre      { get; set; }
        public override string ToString() => Nombre;
    }

    public class Proveedor
    {
        public int    ProveedorID { get; set; }
        public string Nombre      { get; set; }
        public string Telefono    { get; set; }
    }

    public class Producto
    {
        public int      ProductoID  { get; set; }
        public string   Nombre      { get; set; }
        public decimal  Precio      { get; set; }
        public int?     CategoriaID { get; set; }
        public Categoria Categoria  { get; set; }
    }

    // ════════════════════════════════════════════════════════
    //  DBCONTEXT  –  Clase generada por Database First
    // ════════════════════════════════════════════════════════
    public class TiendaContext : DbContext

    {

        public DbSet<Cliente>   Clientes    { get; set; }
        public DbSet<Categoria> Categorias  { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Producto>  Productos   { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder opt)
        {
         
            opt.UseSqlServer(
                @"Server=DESKTOP-OL5KAM0\SQLEXPRESS;Database=TiendaDB;Integrated Security=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder m)
        {
            m.Entity<Cliente>().ToTable("Clientes").HasKey(c => c.ClienteID);
            m.Entity<Categoria>().ToTable("Categorias").HasKey(c => c.CategoriaID);
            m.Entity<Proveedor>().ToTable("Proveedores").HasKey(p => p.ProveedorID);
            m.Entity<Producto>().ToTable("Productos").HasKey(p => p.ProductoID);

            m.Entity<Producto>()
             .HasOne(p => p.Categoria)
             .WithMany()
             .HasForeignKey(p => p.CategoriaID);
        }
    }

    // ════════════════════════════════════════════════════════
    //  ENTRY POINT
    // ════════════════════════════════════════════════════════
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FormMenu());
        }
    }

    // ════════════════════════════════════════════════════════
    //  MENÚ PRINCIPAL
    // ════════════════════════════════════════════════════════
    class FormMenu : Form
    {
        public FormMenu()
        {
            Text          = "Menu Principal";
            Size          = new System.Drawing.Size(300, 270);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox   = false;

            var btnClientes    = new Button { Text = "Clientes",    Location = new System.Drawing.Point(80, 20),  Size = new System.Drawing.Size(120, 36) };
            var btnCategorias  = new Button { Text = "Categorias",  Location = new System.Drawing.Point(80, 66),  Size = new System.Drawing.Size(120, 36) };
            var btnProveedores = new Button { Text = "Proveedores", Location = new System.Drawing.Point(80, 112), Size = new System.Drawing.Size(120, 36) };
            var btnProductos   = new Button { Text = "Productos",   Location = new System.Drawing.Point(80, 158), Size = new System.Drawing.Size(120, 36) };

            btnClientes.Click    += (s, e) => new FormClientes().ShowDialog();
            btnCategorias.Click  += (s, e) => new FormCategorias().ShowDialog();
            btnProveedores.Click += (s, e) => new FormProveedores().ShowDialog();
            btnProductos.Click   += (s, e) => new FormProductos().ShowDialog();

            Controls.AddRange(new Control[] { btnClientes, btnCategorias, btnProveedores, btnProductos });
        }
    }

    // ════════════════════════════════════════════════════════
    //  FORM CLIENTES
    // ════════════════════════════════════════════════════════
    class FormClientes : Form
    {
        Label   lblNombre   = new Label   { Text = "Nombre:",   Location = new System.Drawing.Point(10, 15), AutoSize = true };
        Label   lblApellido = new Label   { Text = "Apellido:", Location = new System.Drawing.Point(10, 50), AutoSize = true };
        Label   lblTelefono = new Label   { Text = "Telefono:", Location = new System.Drawing.Point(10, 85), AutoSize = true };
        TextBox txtNombre   = new TextBox { Location = new System.Drawing.Point(80, 12), Width = 180 };
        TextBox txtApellido = new TextBox { Location = new System.Drawing.Point(80, 47), Width = 180 };
        TextBox txtTelefono = new TextBox { Location = new System.Drawing.Point(80, 82), Width = 180 };
        Button  btnNuevo    = new Button  { Text = "Nuevo",    Location = new System.Drawing.Point(10,  120), Size = new System.Drawing.Size(70, 28) };
        Button  btnGuardar  = new Button  { Text = "Guardar",  Location = new System.Drawing.Point(90,  120), Size = new System.Drawing.Size(70, 28) };
        Button  btnEliminar = new Button  { Text = "Eliminar", Location = new System.Drawing.Point(170, 120), Size = new System.Drawing.Size(70, 28) };
        ListBox lstDatos    = new ListBox { Location = new System.Drawing.Point(10,  160), Size = new System.Drawing.Size(360, 150) };

        Cliente seleccionado = null;

        public FormClientes()
        {
            Text          = "Clientes";
            Size          = new System.Drawing.Size(400, 365);
            StartPosition = FormStartPosition.CenterScreen;

            btnGuardar.Enabled  = false;
            btnEliminar.Enabled = false;

            btnNuevo.Click    += BtnNuevo_Click;
            btnGuardar.Click  += BtnGuardar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            lstDatos.SelectedIndexChanged += Lista_Click;

            Controls.AddRange(new Control[]
            {
                lblNombre, lblApellido, lblTelefono,
                txtNombre, txtApellido, txtTelefono,
                btnNuevo, btnGuardar, btnEliminar, lstDatos
            });

            MostrarLista();
        }

        void BtnNuevo_Click(object s, EventArgs e)
        {
            seleccionado        = null;
            txtNombre.Text      = "";
            txtApellido.Text    = "";
            txtTelefono.Text    = "";
            btnGuardar.Enabled  = true;
            btnEliminar.Enabled = false;
            lstDatos.ClearSelected();
        }

        void BtnGuardar_Click(object s, EventArgs e)
        {
            if (txtNombre.Text == "" || txtApellido.Text == "")
            { MessageBox.Show("Nombre y Apellido son obligatorios."); return; }

            try
            {
                using (var db = new TiendaContext())
                {
                    if (seleccionado == null)
                    {
                        // INSERTAR
                        db.Clientes.Add(new Cliente
                        {
                            Nombre   = txtNombre.Text,
                            Apellido = txtApellido.Text,
                            Telefono = txtTelefono.Text
                        });
                    }
                    else
                    {
                        // ACTUALIZAR
                        var c = db.Clientes.Find(seleccionado.ClienteID);
                        c.Nombre   = txtNombre.Text;
                        c.Apellido = txtApellido.Text;
                        c.Telefono = txtTelefono.Text;
                    }
                    db.SaveChanges();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); return; }

            seleccionado        = null;
            txtNombre.Text      = "";
            txtApellido.Text    = "";
            txtTelefono.Text    = "";
            btnGuardar.Enabled  = false;
            btnEliminar.Enabled = false;
            MostrarLista();
        }

        void BtnEliminar_Click(object s, EventArgs e)
        {
            if (seleccionado == null) return;
            if (MessageBox.Show("¿Desea eliminar este cliente?", "Confirmar",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (var db = new TiendaContext())
                    {
                        // ELIMINAR
                        var c = db.Clientes.Find(seleccionado.ClienteID);
                        if (c != null) { db.Clientes.Remove(c); db.SaveChanges(); }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); return; }

                seleccionado        = null;
                txtNombre.Text      = "";
                txtApellido.Text    = "";
                txtTelefono.Text    = "";
                btnGuardar.Enabled  = false;
                btnEliminar.Enabled = false;
                MostrarLista();
            }
        }

        void Lista_Click(object s, EventArgs e)
        {
            if (lstDatos.SelectedIndex == -1) return;
            using (var db = new TiendaContext())
            {
                var lista = db.Clientes.ToList();
                if (lstDatos.SelectedIndex >= lista.Count) return;
                seleccionado     = lista[lstDatos.SelectedIndex];
                txtNombre.Text   = seleccionado.Nombre;
                txtApellido.Text = seleccionado.Apellido;
                txtTelefono.Text = seleccionado.Telefono;
            }
            btnGuardar.Enabled  = true;
            btnEliminar.Enabled = true;
        }

        void MostrarLista()
        {
            lstDatos.Items.Clear();
            // MOSTRAR (SELECT)
            using (var db = new TiendaContext())
                foreach (var c in db.Clientes.ToList())
                    lstDatos.Items.Add(c.ClienteID + " - " + c.Nombre + " " + c.Apellido);
        }
    }

    // ════════════════════════════════════════════════════════
    //  FORM CATEGORIAS
    // ════════════════════════════════════════════════════════
    class FormCategorias : Form
    {
        Label   lblNombre   = new Label   { Text = "Nombre:", Location = new System.Drawing.Point(10, 15), AutoSize = true };
        TextBox txtNombre   = new TextBox { Location = new System.Drawing.Point(70, 12), Width = 200 };
        Button  btnNuevo    = new Button  { Text = "Nuevo",    Location = new System.Drawing.Point(10,  50), Size = new System.Drawing.Size(70, 28) };
        Button  btnGuardar  = new Button  { Text = "Guardar",  Location = new System.Drawing.Point(90,  50), Size = new System.Drawing.Size(70, 28) };
        Button  btnEliminar = new Button  { Text = "Eliminar", Location = new System.Drawing.Point(170, 50), Size = new System.Drawing.Size(70, 28) };
        ListBox lstDatos    = new ListBox { Location = new System.Drawing.Point(10,  90), Size = new System.Drawing.Size(280, 150) };

        Categoria seleccionada = null;

        public FormCategorias()
        {
            Text          = "Categorias";
            Size          = new System.Drawing.Size(320, 300);
            StartPosition = FormStartPosition.CenterScreen;

            btnGuardar.Enabled  = false;
            btnEliminar.Enabled = false;

            btnNuevo.Click    += BtnNuevo_Click;
            btnGuardar.Click  += BtnGuardar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            lstDatos.SelectedIndexChanged += Lista_Click;

            Controls.AddRange(new Control[]
            { lblNombre, txtNombre, btnNuevo, btnGuardar, btnEliminar, lstDatos });

            MostrarLista();
        }

        void BtnNuevo_Click(object s, EventArgs e)
        {
            seleccionada        = null;
            txtNombre.Text      = "";
            btnGuardar.Enabled  = true;
            btnEliminar.Enabled = false;
            lstDatos.ClearSelected();
        }

        void BtnGuardar_Click(object s, EventArgs e)
        {
            if (txtNombre.Text == "")
            { MessageBox.Show("El nombre es obligatorio."); return; }

            try
            {
                using (var db = new TiendaContext())
                {
                    if (seleccionada == null)
                    {
                        // INSERTAR
                        db.Categorias.Add(new Categoria { Nombre = txtNombre.Text });
                    }
                    else
                    {
                        // ACTUALIZAR
                        var c = db.Categorias.Find(seleccionada.CategoriaID);
                        c.Nombre = txtNombre.Text;
                    }
                    db.SaveChanges();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); return; }

            seleccionada        = null;
            txtNombre.Text      = "";
            btnGuardar.Enabled  = false;
            btnEliminar.Enabled = false;
            MostrarLista();
        }

        void BtnEliminar_Click(object s, EventArgs e)
        {
            if (seleccionada == null) return;
            if (MessageBox.Show("¿Desea eliminar esta categoria?", "Confirmar",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (var db = new TiendaContext())
                    {
                        // ELIMINAR
                        var c = db.Categorias.Find(seleccionada.CategoriaID);
                        if (c != null) { db.Categorias.Remove(c); db.SaveChanges(); }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); return; }

                seleccionada        = null;
                txtNombre.Text      = "";
                btnGuardar.Enabled  = false;
                btnEliminar.Enabled = false;
                MostrarLista();
            }
        }

        void Lista_Click(object s, EventArgs e)
        {
            if (lstDatos.SelectedIndex == -1) return;
            using (var db = new TiendaContext())
            {
                var lista = db.Categorias.ToList();
                if (lstDatos.SelectedIndex >= lista.Count) return;
                seleccionada   = lista[lstDatos.SelectedIndex];
                txtNombre.Text = seleccionada.Nombre;
            }
            btnGuardar.Enabled  = true;
            btnEliminar.Enabled = true;
        }

        void MostrarLista()
        {
            lstDatos.Items.Clear();
            // MOSTRAR (SELECT)
            using (var db = new TiendaContext())
                foreach (var c in db.Categorias.ToList())
                    lstDatos.Items.Add(c.CategoriaID + " - " + c.Nombre);
        }
    }

    // ════════════════════════════════════════════════════════
    //  FORM PROVEEDORES
    // ════════════════════════════════════════════════════════
    class FormProveedores : Form
    {
        Label   lblNombre   = new Label   { Text = "Nombre:",   Location = new System.Drawing.Point(10, 15), AutoSize = true };
        Label   lblTelefono = new Label   { Text = "Telefono:", Location = new System.Drawing.Point(10, 50), AutoSize = true };
        TextBox txtNombre   = new TextBox { Location = new System.Drawing.Point(80, 12), Width = 180 };
        TextBox txtTelefono = new TextBox { Location = new System.Drawing.Point(80, 47), Width = 180 };
        Button  btnNuevo    = new Button  { Text = "Nuevo",    Location = new System.Drawing.Point(10,  85), Size = new System.Drawing.Size(70, 28) };
        Button  btnGuardar  = new Button  { Text = "Guardar",  Location = new System.Drawing.Point(90,  85), Size = new System.Drawing.Size(70, 28) };
        Button  btnEliminar = new Button  { Text = "Eliminar", Location = new System.Drawing.Point(170, 85), Size = new System.Drawing.Size(70, 28) };
        ListBox lstDatos    = new ListBox { Location = new System.Drawing.Point(10, 125), Size = new System.Drawing.Size(360, 150) };

        Proveedor seleccionado = null;

        public FormProveedores()
        {
            Text          = "Proveedores";
            Size          = new System.Drawing.Size(400, 330);
            StartPosition = FormStartPosition.CenterScreen;

            btnGuardar.Enabled  = false;
            btnEliminar.Enabled = false;

            btnNuevo.Click    += BtnNuevo_Click;
            btnGuardar.Click  += BtnGuardar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            lstDatos.SelectedIndexChanged += Lista_Click;

            Controls.AddRange(new Control[]
            {
                lblNombre, lblTelefono, txtNombre, txtTelefono,
                btnNuevo, btnGuardar, btnEliminar, lstDatos
            });

            MostrarLista();
        }

        void BtnNuevo_Click(object s, EventArgs e)
        {
            seleccionado        = null;
            txtNombre.Text      = "";
            txtTelefono.Text    = "";
            btnGuardar.Enabled  = true;
            btnEliminar.Enabled = false;
            lstDatos.ClearSelected();
        }

        void BtnGuardar_Click(object s, EventArgs e)
        {
            if (txtNombre.Text == "")
            { MessageBox.Show("El nombre es obligatorio."); return; }

            try
            {
                using (var db = new TiendaContext())
                {
                    if (seleccionado == null)
                    {
                        // INSERTAR
                        db.Proveedores.Add(new Proveedor
                        {
                            Nombre   = txtNombre.Text,
                            Telefono = txtTelefono.Text
                        });
                    }
                    else
                    {
                        // ACTUALIZAR
                        var p = db.Proveedores.Find(seleccionado.ProveedorID);
                        p.Nombre   = txtNombre.Text;
                        p.Telefono = txtTelefono.Text;
                    }
                    db.SaveChanges();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); return; }

            seleccionado        = null;
            txtNombre.Text      = "";
            txtTelefono.Text    = "";
            btnGuardar.Enabled  = false;
            btnEliminar.Enabled = false;
            MostrarLista();
        }

        void BtnEliminar_Click(object s, EventArgs e)
        {
            if (seleccionado == null) return;
            if (MessageBox.Show("¿Desea eliminar este proveedor?", "Confirmar",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (var db = new TiendaContext())
                    {
                        // ELIMINAR
                        var p = db.Proveedores.Find(seleccionado.ProveedorID);
                        if (p != null) { db.Proveedores.Remove(p); db.SaveChanges(); }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); return; }

                seleccionado        = null;
                txtNombre.Text      = "";
                txtTelefono.Text    = "";
                btnGuardar.Enabled  = false;
                btnEliminar.Enabled = false;
                MostrarLista();
            }
        }

        void Lista_Click(object s, EventArgs e)
        {
            if (lstDatos.SelectedIndex == -1) return;
            using (var db = new TiendaContext())
            {
                var lista = db.Proveedores.ToList();
                if (lstDatos.SelectedIndex >= lista.Count) return;
                seleccionado     = lista[lstDatos.SelectedIndex];
                txtNombre.Text   = seleccionado.Nombre;
                txtTelefono.Text = seleccionado.Telefono;
            }
            btnGuardar.Enabled  = true;
            btnEliminar.Enabled = true;
        }

        void MostrarLista()
        {
            lstDatos.Items.Clear();
            // MOSTRAR (SELECT)
            using (var db = new TiendaContext())
                foreach (var p in db.Proveedores.ToList())
                    lstDatos.Items.Add(p.ProveedorID + " - " + p.Nombre);
        }
    }

    // ════════════════════════════════════════════════════════
    //  FORM PRODUCTOS  (con ComboBox de Categorias)
    // ════════════════════════════════════════════════════════
    class FormProductos : Form
    {
        Label    lblNombre    = new Label    { Text = "Nombre:",    Location = new System.Drawing.Point(10, 15), AutoSize = true };
        Label    lblPrecio    = new Label    { Text = "Precio:",    Location = new System.Drawing.Point(10, 50), AutoSize = true };
        Label    lblCategoria = new Label    { Text = "Categoria:", Location = new System.Drawing.Point(10, 85), AutoSize = true };
        TextBox  txtNombre    = new TextBox  { Location = new System.Drawing.Point(80, 12), Width = 180 };
        TextBox  txtPrecio    = new TextBox  { Location = new System.Drawing.Point(80, 47), Width = 180 };
        ComboBox cmbCategoria = new ComboBox { Location = new System.Drawing.Point(80, 82), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
        Button   btnNuevo     = new Button   { Text = "Nuevo",    Location = new System.Drawing.Point(10,  120), Size = new System.Drawing.Size(70, 28) };
        Button   btnGuardar   = new Button   { Text = "Guardar",  Location = new System.Drawing.Point(90,  120), Size = new System.Drawing.Size(70, 28) };
        Button   btnEliminar  = new Button   { Text = "Eliminar", Location = new System.Drawing.Point(170, 120), Size = new System.Drawing.Size(70, 28) };
        ListBox  lstDatos     = new ListBox  { Location = new System.Drawing.Point(10,  160), Size = new System.Drawing.Size(360, 150) };

        Producto seleccionado = null;

        public FormProductos()
        {
            Text          = "Productos";
            Size          = new System.Drawing.Size(400, 365);
            StartPosition = FormStartPosition.CenterScreen;

            btnGuardar.Enabled  = false;
            btnEliminar.Enabled = false;

            CargarCombo();

            btnNuevo.Click    += BtnNuevo_Click;
            btnGuardar.Click  += BtnGuardar_Click;
            btnEliminar.Click += BtnEliminar_Click;
            lstDatos.SelectedIndexChanged += Lista_Click;

            Controls.AddRange(new Control[]
            {
                lblNombre, lblPrecio, lblCategoria,
                txtNombre, txtPrecio, cmbCategoria,
                btnNuevo, btnGuardar, btnEliminar, lstDatos
            });

            MostrarLista();
        }

        void CargarCombo()
        {
            cmbCategoria.Items.Clear();
            // Carga las categorias desde la base de datos
            using (var db = new TiendaContext())
                foreach (var c in db.Categorias.ToList())
                    cmbCategoria.Items.Add(c);

            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedIndex = 0;
        }

        void BtnNuevo_Click(object s, EventArgs e)
        {
            seleccionado        = null;
            txtNombre.Text      = "";
            txtPrecio.Text      = "";
            btnGuardar.Enabled  = true;
            btnEliminar.Enabled = false;
            CargarCombo();
            lstDatos.ClearSelected();
        }

        void BtnGuardar_Click(object s, EventArgs e)
        {
            if (txtNombre.Text == "")
            { MessageBox.Show("El nombre es obligatorio."); return; }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
            { MessageBox.Show("El precio debe ser un numero valido."); return; }

            if (cmbCategoria.SelectedItem == null)
            { MessageBox.Show("Selecciona una categoria."); return; }

            int catId = ((Categoria)cmbCategoria.SelectedItem).CategoriaID;

            try
            {
                using (var db = new TiendaContext())
                {
                    if (seleccionado == null)
                    {
                        // INSERTAR
                        db.Productos.Add(new Producto
                        {
                            Nombre      = txtNombre.Text,
                            Precio      = precio,
                            CategoriaID = catId
                        });
                    }
                    else
                    {
                        // ACTUALIZAR
                        var p = db.Productos.Find(seleccionado.ProductoID);
                        p.Nombre      = txtNombre.Text;
                        p.Precio      = precio;
                        p.CategoriaID = catId;
                    }
                    db.SaveChanges();
                }
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); return; }

            seleccionado        = null;
            txtNombre.Text      = "";
            txtPrecio.Text      = "";
            btnGuardar.Enabled  = false;
            btnEliminar.Enabled = false;
            MostrarLista();
        }

        void BtnEliminar_Click(object s, EventArgs e)
        {
            if (seleccionado == null) return;
            if (MessageBox.Show("¿Desea eliminar este producto?", "Confirmar",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    using (var db = new TiendaContext())
                    {
                        // ELIMINAR
                        var p = db.Productos.Find(seleccionado.ProductoID);
                        if (p != null) { db.Productos.Remove(p); db.SaveChanges(); }
                    }
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); return; }

                seleccionado        = null;
                txtNombre.Text      = "";
                txtPrecio.Text      = "";
                btnGuardar.Enabled  = false;
                btnEliminar.Enabled = false;
                MostrarLista();
            }
        }

        void Lista_Click(object s, EventArgs e)
        {
            if (lstDatos.SelectedIndex == -1) return;
            using (var db = new TiendaContext())
            {
                var lista = db.Productos.Include(p => p.Categoria).ToList();
                if (lstDatos.SelectedIndex >= lista.Count) return;
                seleccionado   = lista[lstDatos.SelectedIndex];
                txtNombre.Text = seleccionado.Nombre;
                txtPrecio.Text = seleccionado.Precio.ToString();
                CargarCombo();

                // Seleccionar la categoria correcta en el ComboBox
                for (int i = 0; i < cmbCategoria.Items.Count; i++)
                {
                    var c = (Categoria)cmbCategoria.Items[i];
                    if (c.CategoriaID == seleccionado.CategoriaID)
                    { cmbCategoria.SelectedIndex = i; break; }
                }
            }
            btnGuardar.Enabled  = true;
            btnEliminar.Enabled = true;
        }

        void MostrarLista()
        {
            lstDatos.Items.Clear();
            // MOSTRAR (SELECT con JOIN a Categorias)
            using (var db = new TiendaContext())
                foreach (var p in db.Productos.Include(x => x.Categoria).ToList())
                    lstDatos.Items.Add(p.ProductoID + " - " + p.Nombre + " | " + p.Categoria?.Nombre);
        }
    }
}
