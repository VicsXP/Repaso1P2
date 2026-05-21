using Repaso1P2.Models;
using System.Text.Json;

namespace Repaso1P2.Services
{
    public class ProductoService
    {
        private readonly string filePath =
            Path.Combine("wwwroot", "data", "productos.json");

        public List<Libro> ObtenerProductos()
        {
            if (!File.Exists(filePath))
            {
                return new List<Libro>();
            }

            string json = File.ReadAllText(filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Libro>();
            }

            return JsonSerializer.Deserialize<List<Libro>>(json)
                   ?? new List<Libro>();
        }

        public void GuardarProducto(Libro libro)
        {
            List<Libro> productos = ObtenerProductos();

            productos.Add(libro);

            string json = JsonSerializer.Serialize(
                productos,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(filePath, json);
        }
    }
}
