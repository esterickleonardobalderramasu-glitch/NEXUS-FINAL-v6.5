#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Numerics;

namespace NexusVideojuegoEngine.Models3D
{
    public enum TipoMaterial3D
    {
        BlindajeCarbono,
        MetalTitanio,
        EmisivoNeon,
        QuitinaHumeda,
        CarneVisceral,
        HuesoCalcificado
    }

    public struct CaraTriangular3D
    {
        public int A;
        public int B;
        public int C;
        public Color ColorBase;
        public bool Emisivo;
        public TipoMaterial3D Material;
    }

    public class ModeloObj3D
    {
        public List<Vector3> Vertices { get; } = new List<Vector3>();
        public List<CaraTriangular3D> Caras { get; } = new List<CaraTriangular3D>();

        public void AgregarCaja(
            float cx, float cy, float cz,
            float wx, float wy, float hz,
            Color color, bool emisivo = false,
            TipoMaterial3D material = TipoMaterial3D.BlindajeCarbono)
        {
            AgregarCajaRotada(cx, cy, cz, wx, wy, hz, 0f, 0f, 0f, color, emisivo, material);
        }

        public void AgregarCajaRotada(
            float cx, float cy, float cz,
            float wx, float wy, float hz,
            float rotXGrados, float rotYGrados, float rotZGrados,
            Color color, bool emisivo = false,
            TipoMaterial3D material = TipoMaterial3D.BlindajeCarbono)
        {
            AgregarPrismaTrapezoidal(cx, cy, cz, wx, wy, wx, wy, hz, rotXGrados, rotYGrados, rotZGrados, color, color, emisivo, material);
        }

        /// <summary>
        /// Construye una placa de blindaje biselada en una sola malla cerrada (sin caras superpuestas).
        /// </summary>
        public void AgregarPlacaBiselada(
            float cx, float cy, float cz,
            float wx, float wy, float hz,
            float rotXGrados, float rotYGrados, float rotZGrados,
            Color colorBase, Color colorBisel,
            TipoMaterial3D material = TipoMaterial3D.BlindajeCarbono)
        {
            AgregarPrismaTrapezoidal(
                cx, cy, cz,
                wx, wy,
                wx * 0.85f, wy * 0.85f,
                hz,
                rotXGrados, rotYGrados, rotZGrados,
                colorBase, colorBisel, false, material);
        }

        private void AgregarPrismaTrapezoidal(
            float cx, float cy, float cz,
            float wxInf, float wyInf,
            float wxSup, float wySup,
            float hz,
            float rotXGrados, float rotYGrados, float rotZGrados,
            Color colorCuerpo, Color colorTapa,
            bool emisivo, TipoMaterial3D material)
        {
            if (emisivo) material = TipoMaterial3D.EmisivoNeon;

            float hx1 = wxInf * 0.5f;
            float hy1 = wyInf * 0.5f;
            float hx2 = wxSup * 0.5f;
            float hy2 = wySup * 0.5f;
            float hZ = hz * 0.5f;
            int baseIdx = Vertices.Count;

            Vector3[] locales =
            {
                new Vector3(-hx1, -hy1, -hZ),
                new Vector3( hx1, -hy1, -hZ),
                new Vector3( hx1,  hy1, -hZ),
                new Vector3(-hx1,  hy1, -hZ),
                new Vector3(-hx2, -hy2,  hZ),
                new Vector3( hx2, -hy2,  hZ),
                new Vector3( hx2,  hy2,  hZ),
                new Vector3(-hx2,  hy2,  hZ)
            };

            Matrix4x4 rot = CrearMatrizRotacion(rotXGrados, rotYGrados, rotZGrados);
            Vector3 centro = new Vector3(cx, cy, cz);

            for (int i = 0; i < 8; i++)
            {
                Vertices.Add(Vector3.Transform(locales[i], rot) + centro);
            }

            int[,] tris =
            {
                { 4, 5, 6 }, { 4, 6, 7 }, // Superior (+Z)
                { 0, 2, 1 }, { 0, 3, 2 }, // Inferior (-Z)
                { 0, 1, 5 }, { 0, 5, 4 }, // Lateral (-Y)
                { 2, 3, 7 }, { 2, 7, 6 }, // Lateral (+Y)
                { 1, 2, 6 }, { 1, 6, 5 }, // Frontal (+X)
                { 3, 0, 4 }, { 3, 4, 7 }  // Trasera (-X)
            };

            for (int i = 0; i < 12; i++)
            {
                Caras.Add(new CaraTriangular3D
                {
                    A = baseIdx + tris[i, 0],
                    B = baseIdx + tris[i, 1],
                    C = baseIdx + tris[i, 2],
                    ColorBase = i < 2 ? colorTapa : colorCuerpo,
                    Emisivo = emisivo,
                    Material = material
                });
            }
        }

        public void AgregarCilindroRotado(
            float cx, float cy, float cz,
            float radioInfX, float radioInfY,
            float radioSupX, float radioSupY,
            float altura, int segmentos,
            float rotXGrados, float rotYGrados, float rotZGrados,
            Color color, bool emisivo = false,
            TipoMaterial3D material = TipoMaterial3D.MetalTitanio)
        {
            if (emisivo) material = TipoMaterial3D.EmisivoNeon;
            segmentos = Math.Clamp(segmentos, 6, 10);

            float hz = altura * 0.5f;
            Matrix4x4 rot = CrearMatrizRotacion(rotXGrados, rotYGrados, rotZGrados);
            Vector3 centro = new Vector3(cx, cy, cz);

            int idxBotCenter = Vertices.Count;
            Vertices.Add(Vector3.Transform(new Vector3(0f, 0f, -hz), rot) + centro);

            int idxTopCenter = Vertices.Count;
            Vertices.Add(Vector3.Transform(new Vector3(0f, 0f, hz), rot) + centro);

            int baseRing = Vertices.Count;
            for (int i = 0; i < segmentos; i++)
            {
                float ang = (i / (float)segmentos) * MathF.PI * 2f;
                float cos = MathF.Cos(ang);
                float sin = MathF.Sin(ang);

                Vector3 vBot = new Vector3(cos * radioInfX, sin * radioInfY, -hz);
                Vector3 vTop = new Vector3(cos * radioSupX, sin * radioSupY, hz);

                Vertices.Add(Vector3.Transform(vBot, rot) + centro);
                Vertices.Add(Vector3.Transform(vTop, rot) + centro);
            }

            for (int i = 0; i < segmentos; i++)
            {
                int next = (i + 1) % segmentos;
                int b0 = baseRing + i * 2;
                int t0 = b0 + 1;
                int b1 = baseRing + next * 2;
                int t1 = b1 + 1;

                Caras.Add(new CaraTriangular3D { A = b0, B = b1, C = t1, ColorBase = color, Emisivo = emisivo, Material = material });
                Caras.Add(new CaraTriangular3D { A = b0, B = t1, C = t0, ColorBase = color, Emisivo = emisivo, Material = material });
                Caras.Add(new CaraTriangular3D { A = idxTopCenter, B = t0, C = t1, ColorBase = color, Emisivo = emisivo, Material = material });
                Caras.Add(new CaraTriangular3D { A = idxBotCenter, B = b1, C = b0, ColorBase = color, Emisivo = emisivo, Material = material });
            }
        }

        public void AgregarPiramide(
            float cx, float cy, float zBase, float zPunta,
            float rx, float ry, Color color, bool emisivo = false,
            TipoMaterial3D material = TipoMaterial3D.HuesoCalcificado)
        {
            if (emisivo) material = TipoMaterial3D.EmisivoNeon;

            int baseIdx = Vertices.Count;
            Vertices.Add(new Vector3(cx - rx, cy - ry, zBase));
            Vertices.Add(new Vector3(cx + rx, cy - ry, zBase));
            Vertices.Add(new Vector3(cx + rx, cy + ry, zBase));
            Vertices.Add(new Vector3(cx - rx, cy + ry, zBase));
            Vertices.Add(new Vector3(cx, cy, zPunta));

            bool apuntaArriba = zPunta >= zBase;
            int[,] tris = apuntaArriba
                ? new[,] { { 0, 1, 4 }, { 1, 2, 4 }, { 2, 3, 4 }, { 3, 0, 4 }, { 0, 2, 1 }, { 0, 3, 2 } }
                : new[,] { { 1, 0, 4 }, { 2, 1, 4 }, { 3, 2, 4 }, { 0, 3, 4 }, { 0, 1, 2 }, { 0, 2, 3 } };

            for (int i = 0; i < 6; i++)
            {
                Caras.Add(new CaraTriangular3D
                {
                    A = baseIdx + tris[i, 0],
                    B = baseIdx + tris[i, 1],
                    C = baseIdx + tris[i, 2],
                    ColorBase = color,
                    Emisivo = emisivo,
                    Material = material
                });
            }
        }

        public void AgregarOctaedro(
            float cx, float cy, float cz,
            float rx, float ry, float rz,
            Color color, bool emisivo = false,
            TipoMaterial3D material = TipoMaterial3D.MetalTitanio)
        {
            if (emisivo) material = TipoMaterial3D.EmisivoNeon;

            int baseIdx = Vertices.Count;
            Vertices.Add(new Vector3(cx, cy, cz + rz));
            Vertices.Add(new Vector3(cx, cy, cz - rz));
            Vertices.Add(new Vector3(cx + rx, cy, cz));
            Vertices.Add(new Vector3(cx, cy + ry, cz));
            Vertices.Add(new Vector3(cx - rx, cy, cz));
            Vertices.Add(new Vector3(cx, cy - ry, cz));

            int[,] tris =
            {
                { 0, 2, 3 }, { 0, 3, 4 }, { 0, 4, 5 }, { 0, 5, 2 },
                { 1, 3, 2 }, { 1, 4, 3 }, { 1, 5, 4 }, { 1, 2, 5 }
            };

            for (int i = 0; i < 8; i++)
            {
                Caras.Add(new CaraTriangular3D
                {
                    A = baseIdx + tris[i, 0],
                    B = baseIdx + tris[i, 1],
                    C = baseIdx + tris[i, 2],
                    ColorBase = color,
                    Emisivo = emisivo,
                    Material = material
                });
            }
        }

        public void AgregarEsferaLowPoly(
            float cx, float cy, float cz,
            float rx, float ry, float rz,
            Color color, bool emisivo = false,
            TipoMaterial3D material = TipoMaterial3D.QuitinaHumeda)
        {
            if (emisivo) material = TipoMaterial3D.EmisivoNeon;

            const float t = 1.61803399f;
            Vector3[] baseVerts =
            {
                Vector3.Normalize(new Vector3(-1f,  t,  0f)),
                Vector3.Normalize(new Vector3( 1f,  t,  0f)),
                Vector3.Normalize(new Vector3(-1f, -t,  0f)),
                Vector3.Normalize(new Vector3( 1f, -t,  0f)),
                Vector3.Normalize(new Vector3( 0f, -1f,  t)),
                Vector3.Normalize(new Vector3( 0f,  1f,  t)),
                Vector3.Normalize(new Vector3( 0f, -1f, -t)),
                Vector3.Normalize(new Vector3( 0f,  1f, -t)),
                Vector3.Normalize(new Vector3( t,  0f, -1f)),
                Vector3.Normalize(new Vector3( t,  0f,  1f)),
                Vector3.Normalize(new Vector3(-t,  0f, -1f)),
                Vector3.Normalize(new Vector3(-t,  0f,  1f))
            };

            int baseIdx = Vertices.Count;
            for (int i = 0; i < baseVerts.Length; i++)
            {
                Vertices.Add(new Vector3(
                    cx + baseVerts[i].X * rx,
                    cy + baseVerts[i].Y * ry,
                    cz + baseVerts[i].Z * rz));
            }

            int[,] tris =
            {
                { 0, 11, 5 }, { 0, 5, 1 }, { 0, 1, 7 }, { 0, 7, 10 }, { 0, 10, 11 },
                { 1, 5, 9 }, { 5, 11, 4 }, { 11, 10, 2 }, { 10, 7, 6 }, { 7, 1, 8 },
                { 3, 9, 4 }, { 3, 4, 2 }, { 3, 2, 6 }, { 3, 6, 8 }, { 3, 8, 9 },
                { 4, 9, 5 }, { 2, 4, 11 }, { 6, 2, 10 }, { 8, 6, 7 }, { 9, 8, 1 }
            };

            for (int i = 0; i < 20; i++)
            {
                Caras.Add(new CaraTriangular3D
                {
                    A = baseIdx + tris[i, 0],
                    B = baseIdx + tris[i, 1],
                    C = baseIdx + tris[i, 2],
                    ColorBase = color,
                    Emisivo = emisivo,
                    Material = material
                });
            }
        }

        private static Matrix4x4 CrearMatrizRotacion(float rx, float ry, float rz)
        {
            if (Math.Abs(rx) <= 0.001f && Math.Abs(ry) <= 0.001f && Math.Abs(rz) <= 0.001f)
                return Matrix4x4.Identity;

            const float deg2Rad = (float)(Math.PI / 180.0);
            return Matrix4x4.CreateRotationX(rx * deg2Rad)
                 * Matrix4x4.CreateRotationY(ry * deg2Rad)
                 * Matrix4x4.CreateRotationZ(rz * deg2Rad);
        }

        public static ModeloObj3D? CargarDesdeArchivo(string ruta, Color colorPorDefecto, bool normalizarEscala = true)
        {
            if (!File.Exists(ruta)) return null;

            var modelo = new ModeloObj3D();
            Color colorActual = colorPorDefecto;
            bool emisivoActual = false;
            TipoMaterial3D matActual = TipoMaterial3D.BlindajeCarbono;

            foreach (string rawLine in File.ReadLines(ruta))
            {
                string line = rawLine.Trim();
                if (line.Length == 0 || line[0] == '#') continue;

                if (line.StartsWith("v ", StringComparison.Ordinal))
                {
                    string[] p = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                    if (p.Length >= 4
                        && float.TryParse(p[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float vx)
                        && float.TryParse(p[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float vy)
                        && float.TryParse(p[3], NumberStyles.Float, CultureInfo.InvariantCulture, out float vz))
                    {
                        modelo.Vertices.Add(new Vector3(vx, vz, vy));
                    }
                }
                else if (line.StartsWith("usemtl ", StringComparison.Ordinal) || line.StartsWith("g ", StringComparison.Ordinal))
                {
                    string tag = line.Substring(line.IndexOf(' ') + 1).ToLowerInvariant();
                    if (tag.Contains("neon") || tag.Contains("visor") || tag.Contains("glow") || tag.Contains("plasma") || tag.Contains("red"))
                    {
                        colorActual = Color.FromArgb(255, 24, 52);
                        emisivoActual = true;
                        matActual = TipoMaterial3D.EmisivoNeon;
                    }
                    else
                    {
                        colorActual = colorPorDefecto;
                        emisivoActual = false;
                        matActual = TipoMaterial3D.BlindajeCarbono;
                    }
                }
                else if (line.StartsWith("f ", StringComparison.Ordinal))
                {
                    string[] p = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
                    if (p.Length < 4) continue;

                    int maxVerts = Math.Min(p.Length - 1, 16);
                    int[] indices = new int[maxVerts];
                    int count = 0;

                    for (int i = 1; i < p.Length && count < maxVerts; i++)
                    {
                        string vToken = p[i].Split('/')[0];
                        if (int.TryParse(vToken, NumberStyles.Integer, CultureInfo.InvariantCulture, out int idx))
                        {
                            idx = idx > 0 ? idx - 1 : modelo.Vertices.Count + idx;
                            if (idx >= 0 && idx < modelo.Vertices.Count)
                                indices[count++] = idx;
                        }
                    }

                    for (int i = 1; i < count - 1; i++)
                    {
                        modelo.Caras.Add(new CaraTriangular3D
                        {
                            A = indices[0],
                            B = indices[i],
                            C = indices[i + 1],
                            ColorBase = colorActual,
                            Emisivo = emisivoActual,
                            Material = matActual
                        });
                    }
                }
            }

            if (modelo.Vertices.Count == 0 || modelo.Caras.Count == 0) return null;

            if (normalizarEscala)
            {
                Vector3 min = modelo.Vertices[0];
                Vector3 max = modelo.Vertices[0];
                foreach (Vector3 v in modelo.Vertices)
                {
                    min = Vector3.Min(min, v);
                    max = Vector3.Max(max, v);
                }

                Vector3 centro = (min + max) * 0.5f;
                float maxDim = Math.Max(0.001f, Math.Max(max.X - min.X, Math.Max(max.Y - min.Y, max.Z - min.Z)));
                float inv = 1f / maxDim;

                for (int i = 0; i < modelo.Vertices.Count; i++)
                {
                    Vector3 v = modelo.Vertices[i];
                    modelo.Vertices[i] = new Vector3(
                        (v.X - centro.X) * inv,
                        (v.Y - centro.Y) * inv,
                        (v.Z - min.Z) * inv);
                }
            }

            return modelo;
        }
    }
}