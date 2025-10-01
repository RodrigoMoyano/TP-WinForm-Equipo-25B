using System;

namespace dominio
{
    public class Imagen
    {
        public int Id { get; set; }
        public int IdArticulo { get; set; }  // Cambiado de Articulo a int
        public string ImagenUrl { get; set; }

        public override string ToString()
        {
            return ImagenUrl;
        }
    }
}