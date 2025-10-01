using dominio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using negocio;
using System.Configuration;
using System.IO;

namespace presentacion
{
    public partial class frmAltaArticulo : Form
    {
        private Articulo articulos = null;
        private OpenFileDialog archivo = null;

        public frmAltaArticulo()
        {
            InitializeComponent();
        }

        public frmAltaArticulo(Articulo articulos)
        {
            InitializeComponent();
            this.articulos = articulos;
            Text = "Modificar Articulo";
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            ArticuloNegocio negocio = new ArticuloNegocio();
            ImagenNegocio imagenNegocio = new ImagenNegocio();

            try
            {
                if (articulos == null)
                    articulos = new Articulo();

                articulos.Codigo = txtCodigo.Text;
                articulos.Nombre = txtNombre.Text;
                articulos.Descripcion = txtDescripcion.Text;
                articulos.Precio = decimal.Parse(txtPrecio.Text);
                articulos.Categoria = (Categoria)cboCategoria.SelectedItem;
                articulos.Marca = (Marca)cboMarca.SelectedItem;

                if (articulos.Id != 0)
                {
                    // MODIFICAR
                    negocio.modificar(articulos);

                    // Actualizar imagen
                    imagenNegocio.eliminarPorArticulo(articulos.Id);
                    if (!string.IsNullOrEmpty(txtUrlImagen.Text))
                    {
                        Imagen img = new Imagen
                        {
                            IdArticulo = articulos.Id,
                            ImagenUrl = txtUrlImagen.Text
                        };
                        imagenNegocio.agregar(img);
                    }

                    MessageBox.Show("Modificado exitosamente");
                }
                else
                {
                    // AGREGAR NUEVO
                    int nuevoId = negocio.agregar(articulos);
                    articulos.Id = nuevoId;

                    if (!string.IsNullOrEmpty(txtUrlImagen.Text))
                    {
                        Imagen img = new Imagen
                        {
                            IdArticulo = articulos.Id,
                            ImagenUrl = txtUrlImagen.Text
                        };
                        imagenNegocio.agregar(img);
                    }

                    MessageBox.Show("Agregado exitosamente");
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void frmAltaArticulos_Load(object sender, EventArgs e)
        {
            MarcaNegocio marcasNegocio = new MarcaNegocio();
            cboMarca.ValueMember = "Id";
            cboMarca.DisplayMember = "Descripcion";

            CategoriaNegocio categoriasNegocio = new CategoriaNegocio();
            cboCategoria.ValueMember = "Id";
            cboCategoria.DisplayMember = "Descripcion";

            try
            {
                cboCategoria.DataSource = categoriasNegocio.listar();
                cboMarca.DataSource = marcasNegocio.listar();

                if (articulos != null)
                {
                    txtCodigo.Text = articulos.Codigo;
                    txtNombre.Text = articulos.Nombre;
                    txtDescripcion.Text = articulos.Descripcion;
                    txtPrecio.Text = articulos.Precio.ToString();
                    cboCategoria.SelectedValue = articulos.Categoria.Id;
                    cboMarca.SelectedValue = articulos.Marca.Id;

                    // Cargar imagen si existe
                    ImagenNegocio imagenNegocio = new ImagenNegocio();
                    var imagenes = imagenNegocio.listarPorArticulo(articulos.Id);
                    if (imagenes.Count > 0)
                    {
                        txtUrlImagen.Text = imagenes[0].ImagenUrl;
                        cargarImagen(imagenes[0].ImagenUrl);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void cargarImagen(string imagen)
        {
            try
            {
                pbxArticulo.Load(imagen);
            }
            catch (Exception)
            {
                pbxArticulo.Load("https://commercial.bunn.com/img/image-not-available.png");
            }
        }

        private void txtUrlImagen_Leave(object sender, EventArgs e)
        {
            cargarImagen(txtUrlImagen.Text);
        }

        private void btnAgregarImagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog archivo = new OpenFileDialog();
            archivo.Filter = "jpg|*.jpg|png|*.png|jpeg|*.jpeg";
            if (archivo.ShowDialog() == DialogResult.OK)
            {
                txtUrlImagen.Text = archivo.FileName;
                cargarImagen(archivo.FileName);
            }
        }


        private int ObtenerUltimoIdInsertado()
        {
            AccesoDatos datos = new AccesoDatos();
            try
            {
                datos.setearConsulta("SELECT MAX(Id) as UltimoId FROM ARTICULOS");
                datos.ejecutarLectura();

                if (datos.Lector.Read())
                {
                    return (int)datos.Lector["UltimoId"];
                }
                return 0;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                datos.cerrarConexion();
            }
        }
    }


}
