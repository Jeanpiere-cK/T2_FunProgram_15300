using Grupo4;
using System.Net.Http.Headers;

namespace T2_FunProgram_15300
{
    public partial class Form1 : Form
    {
        private List<Producto> G4_productos = new List<Producto>();
        private List<Categoría> G4_categorias = new List<Categoría>();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnMenor_Click(object sender, EventArgs e)
        {

            List<Producto> productosOrdenados = new List<Producto>(G4_productos);


            for (int i = 0; i < productosOrdenados.Count - 1; i++)
            {
                for (int j = 0; j < productosOrdenados.Count - i - 1; j++)
                {
                    if (productosOrdenados[j].G4_precio > productosOrdenados[j + 1].G4_precio)
                    {

                        var temp = productosOrdenados[j];
                        productosOrdenados[j] = productosOrdenados[j + 1];
                        productosOrdenados[j + 1] = temp;
                    }
                }
            }

            lstProductos.Items.Clear();
            foreach (var producto in productosOrdenados)
            {
                lstProductos.Items.Add(
                    $"Nombre: {producto.G4_nombre}  |  Cantidad: {producto.G4_cantidad}  |  Precio: {producto.G4_precio:C}  |  Categoría: {producto.G4_categoría}"
                );
            }
        }

        private void btnMayor_Click(object sender, EventArgs e)
        {

            List<Producto> productosOrdenados = new List<Producto>(G4_productos);


            for (int i = 0; i < productosOrdenados.Count - 1; i++)
            {
                for (int j = 0; j < productosOrdenados.Count - i - 1; j++)
                {

                    if (productosOrdenados[j].G4_precio < productosOrdenados[j + 1].G4_precio)
                    {
                        var temp = productosOrdenados[j];
                        productosOrdenados[j] = productosOrdenados[j + 1];
                        productosOrdenados[j + 1] = temp;
                    }
                }
            }


            lstProductos.Items.Clear();
            foreach (var producto in productosOrdenados)
            {
                lstProductos.Items.Add(
                    $"Nombre: {producto.G4_nombre}  |  Cantidad: {producto.G4_cantidad}  |  Precio: {producto.G4_precio:C}  |  Categoría: {producto.G4_categoría}"
                );
            }
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void btnRegistrar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtCategoría.Text) || !double.TryParse(txtPrecio.Text, out double precio) || !int.TryParse(txtCantidad.Text, out int cantidad))
            {
                MessageBox.Show("Por favor, complete todos los campos correctamente.");
                return;
            }
            if (G4_productos.Any(p => p.G4_nombre.Equals(txtNombre.Text, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show($"Ya existe un producto con el nombre '{txtNombre.Text}'. Por favor, elija un nombre diferente o edite el producto existente.");
                return;
            }
            Producto nuevoProducto = new Producto(txtNombre.Text, txtCategoría.Text, precio, cantidad);
            G4_productos.Add(nuevoProducto);

            var categoria = G4_categorias.FirstOrDefault(c => c.G4_Nombre == nuevoProducto.G4_categoría);
            if (categoria == null)
            {
                categoria = new Categoría { G4_Nombre = nuevoProducto.G4_categoría };
                G4_categorias.Add(categoria);
            }
            categoria.AgregarProducto(nuevoProducto);

            txtNombre.Clear();
            txtCategoría.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
            ActualizarListaProductos();
            MessageBox.Show("Producto registrado exitosamente.");
        }
        private void ActualizarListaProductos()
        {
            lstProductos.Items.Clear();
            foreach (var producto in G4_productos)
            {
                lstProductos.Items.Add($"Nombre: {producto.G4_nombre}  |  Cantidad: {producto.G4_cantidad}  |  Precio: {producto.G4_precio:C}  |  Categoría: {producto.G4_categoría}");
            }

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBuscar_Click_2(object sender, EventArgs e)
        {
            string nombreBusqueda = txtBuscar.Text.ToLower();
            var productosEncontrados = G4_productos.Where(p => p.G4_nombre.ToLower().Contains(nombreBusqueda)).ToList();

            lstProductos.Items.Clear();
            foreach (var producto in productosEncontrados)
            {
                lstProductos.Items.Add($"Nombre: {producto.G4_nombre}  |  Cantidad: {producto.G4_cantidad}  |  Precio: {producto.G4_precio:C}  |  Categoría: {producto.G4_categoría}");
            }
            txtNombre.Clear();
            txtCategoría.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
        }

        private void lstProductos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnMostrarTotal_Click(object sender, EventArgs e)
        {
            lstProductos.Items.Clear();
            foreach (var categoria in G4_categorias)
            {
                lstProductos.Items.Add($"{categoria.G4_Nombre}: {categoria.CalcularTotalProductos()} unidades");
            }
            txtNombre.Clear();
            txtCategoría.Clear();
            txtPrecio.Clear();
            txtCantidad.Clear();
        }
    }
}
