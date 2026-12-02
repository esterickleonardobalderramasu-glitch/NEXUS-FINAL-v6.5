using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace NexusVideojuegoEngine
{
    public static class GestorRecursos
    {
        public static Image CargarImagen(string nombreArchivo)
        {
            try
            {
                string ruta = Path.Combine(Application.StartupPath, "Assets", nombreArchivo);
                if (File.Exists(ruta))
                {
                    byte[] bytes = File.ReadAllBytes(ruta);
                    using (MemoryStream ms = new MemoryStream(bytes))
                    {
                        return Image.FromStream(ms);
                    }
                }
            }
            catch
            {
                // Si el archivo tiene formato no soportado (ej. WebP renombrado), no rompe el juego
            }
            return null;
        }
    }
}