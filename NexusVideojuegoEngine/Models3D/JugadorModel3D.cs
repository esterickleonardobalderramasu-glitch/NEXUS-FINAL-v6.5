#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Numerics;

namespace NexusVideojuegoEngine.Models3D
{
    public static class JugadorModel3D
    {
        private static ModeloObj3D? _modeloCache;

        public static ModeloObj3D CrearCyberNinjaSigilo()
        {
            if (_modeloCache != null)
                return _modeloCache;

            string rutaProyecto = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Models3D", "cyber_ninja.obj");
            string[] rutasPosibles =
            {
                rutaProyecto,
                @"C:\Models3D\cyber_ninja.obj"
            };

            Color negroCarbono = Color.FromArgb(24, 28, 36);

            foreach (string ruta in rutasPosibles)
            {
                ModeloObj3D? cargado = ModeloObj3D.CargarDesdeArchivo(ruta, negroCarbono, normalizarEscala: true);
                if (cargado != null)
                {
                    AjustarOrientacionYEscala(cargado, alturaObjetivo: 52f);
                    AplicarAcabadoCyberNeon(cargado);
                    _modeloCache = cargado;
                    return _modeloCache;
                }
            }

            throw new FileNotFoundException($"No se encontró cyber_ninja.obj en: {rutaProyecto}");
        }

        public static JugadorAnimado3D CrearInstanciaAnimada(float alturaObjetivo = 52f)
        {
            ModeloObj3D modeloBase = CrearCyberNinjaSigilo();
            return new JugadorAnimado3D(modeloBase, alturaReferencia: alturaObjetivo);
        }

        public static void LimpiarCache()
        {
            _modeloCache = null;
        }

        private static void AjustarOrientacionYEscala(ModeloObj3D modelo, float alturaObjetivo)
        {
            if (modelo.Vertices.Count == 0) return;

            Vector3 min = modelo.Vertices[0];
            Vector3 max = modelo.Vertices[0];
            for (int i = 1; i < modelo.Vertices.Count; i++)
            {
                min = Vector3.Min(min, modelo.Vertices[i]);
                max = Vector3.Max(max, modelo.Vertices[i]);
            }

            float tamY = max.Y - min.Y;
            float tamZ = max.Z - min.Z;

            if (tamY > tamZ * 1.2f)
            {
                float centroY = (min.Y + max.Y) * 0.5f;
                float centroZ = (min.Z + max.Z) * 0.5f;

                for (int i = 0; i < modelo.Vertices.Count; i++)
                {
                    Vector3 v = modelo.Vertices[i];
                    modelo.Vertices[i] = new Vector3(v.X, v.Z - centroZ, v.Y - centroY);
                }

                min = modelo.Vertices[0];
                max = modelo.Vertices[0];
                for (int i = 1; i < modelo.Vertices.Count; i++)
                {
                    min = Vector3.Min(min, modelo.Vertices[i]);
                    max = Vector3.Max(max, modelo.Vertices[i]);
                }
            }

            float alturaActual = Math.Max(0.001f, max.Z - min.Z);
            float factorEscala = alturaObjetivo / alturaActual;
            float centroX = (min.X + max.X) * 0.5f;
            float centroYFinal = (min.Y + max.Y) * 0.5f;

            for (int i = 0; i < modelo.Vertices.Count; i++)
            {
                Vector3 v = modelo.Vertices[i];
                modelo.Vertices[i] = new Vector3(
                    (v.X - centroX) * factorEscala,
                    (v.Y - centroYFinal) * factorEscala,
                    (v.Z - min.Z) * factorEscala);
            }
        }

        private static void AplicarAcabadoCyberNeon(ModeloObj3D modelo)
        {
            Color negroCarbono = Color.FromArgb(24, 28, 36);
            Color grisBlindaje = Color.FromArgb(44, 50, 62);
            Color titanioAcero = Color.FromArgb(66, 74, 90);
            Color rojoNeon = Color.FromArgb(255, 24, 52);

            for (int i = 0; i < modelo.Caras.Count; i++)
            {
                CaraTriangular3D cara = modelo.Caras[i];

                if (cara.Emisivo)
                {
                    cara.ColorBase = rojoNeon;
                    cara.Material = TipoMaterial3D.EmisivoNeon;
                    modelo.Caras[i] = cara;
                    continue;
                }

                Vector3 vA = modelo.Vertices[cara.A];
                Vector3 vB = modelo.Vertices[cara.B];
                Vector3 vC = modelo.Vertices[cara.C];
                Vector3 normal = Vector3.Cross(vB - vA, vC - vA);
                if (normal.LengthSquared() > 0.0001f)
                    normal = Vector3.Normalize(normal);

                if (normal.Z > 0.55f)
                {
                    cara.ColorBase = titanioAcero;
                    cara.Material = TipoMaterial3D.MetalTitanio;
                }
                else if (Math.Abs(normal.X) > 0.5f)
                {
                    cara.ColorBase = grisBlindaje;
                    cara.Material = TipoMaterial3D.BlindajeCarbono;
                }
                else
                {
                    cara.ColorBase = negroCarbono;
                    cara.Material = TipoMaterial3D.BlindajeCarbono;
                }

                modelo.Caras[i] = cara;
            }
        }
    }

    public sealed class JugadorAnimado3D
    {
        private enum HuesoId
        {
            Pelvis = 0,
            Torso = 1,
            Cabeza = 2,
            BrazoIzq = 3,
            BrazoDer = 4,
            PiernaIzq = 5,
            PiernaDer = 6,
            Cantidad = 7
        }

        private sealed class Hueso3D
        {
            public HuesoId Id { get; }
            public int IndicePadre { get; }
            public Vector3 Pivote { get; set; }
            public Matrix4x4 MatrizLocal { get; set; } = Matrix4x4.Identity;
            public Matrix4x4 MatrizGlobal { get; set; } = Matrix4x4.Identity;

            public Hueso3D(HuesoId id, int indicePadre, Vector3 pivote)
            {
                Id = id;
                IndicePadre = indicePadre;
                Pivote = pivote;
            }
        }

        private struct PesosHueso
        {
            public float Pelvis;
            public float Torso;
            public float Cabeza;
            public float BrazoIzq;
            public float BrazoDer;
            public float PiernaIzq;
            public float PiernaDer;
        }

        private readonly Vector3[] _verticesBase;
        private readonly PesosHueso[] _pesos;
        private readonly Hueso3D[] _huesos = new Hueso3D[(int)HuesoId.Cantidad];

        private float _cicloPaso;
        private float _tiempoRespiro;
        private float _velSuave;
        private float _dashSuave;
        private float _ataqueSuave;

        public ModeloObj3D Modelo { get; }

        public JugadorAnimado3D(ModeloObj3D modeloBase, float alturaReferencia = 52f)
        {
            _verticesBase = modeloBase.Vertices.ToArray();
            _pesos = new PesosHueso[_verticesBase.Length];

            Vector3 min = new Vector3(-12f, -10f, 0f);
            Vector3 max = new Vector3(12f, 10f, Math.Max(1f, alturaReferencia));

            if (_verticesBase.Length > 0)
            {
                min = _verticesBase[0];
                max = _verticesBase[0];
                for (int i = 1; i < _verticesBase.Length; i++)
                {
                    min = Vector3.Min(min, _verticesBase[i]);
                    max = Vector3.Max(max, _verticesBase[i]);
                }
            }

            float minZ = min.Z;
            float altoZ = Math.Max(1f, max.Z - min.Z);
            float centroX = (min.X + max.X) * 0.5f;
            float centroY = (min.Y + max.Y) * 0.5f;
            float anchoX = Math.Max(1f, max.X - min.X);

            // Jerarquía de huesos: Pelvis es raíz; Torso cuelga de Pelvis; Cabeza y Brazos cuelgan de Torso; Piernas cuelgan de Pelvis
            _huesos[(int)HuesoId.Pelvis] = new Hueso3D(
                HuesoId.Pelvis, -1, new Vector3(centroX, centroY, minZ + altoZ * 0.45f));

            _huesos[(int)HuesoId.Torso] = new Hueso3D(
                HuesoId.Torso, (int)HuesoId.Pelvis, new Vector3(centroX, centroY, minZ + altoZ * 0.50f));

            _huesos[(int)HuesoId.Cabeza] = new Hueso3D(
                HuesoId.Cabeza, (int)HuesoId.Torso, new Vector3(centroX, centroY, minZ + altoZ * 0.78f));

            _huesos[(int)HuesoId.BrazoIzq] = new Hueso3D(
                HuesoId.BrazoIzq, (int)HuesoId.Torso, new Vector3(centroX - anchoX * 0.30f, centroY, minZ + altoZ * 0.72f));

            _huesos[(int)HuesoId.BrazoDer] = new Hueso3D(
                HuesoId.BrazoDer, (int)HuesoId.Torso, new Vector3(centroX + anchoX * 0.30f, centroY, minZ + altoZ * 0.72f));

            _huesos[(int)HuesoId.PiernaIzq] = new Hueso3D(
                HuesoId.PiernaIzq, (int)HuesoId.Pelvis, new Vector3(centroX - anchoX * 0.16f, centroY, minZ + altoZ * 0.44f));

            _huesos[(int)HuesoId.PiernaDer] = new Hueso3D(
                HuesoId.PiernaDer, (int)HuesoId.Pelvis, new Vector3(centroX + anchoX * 0.16f, centroY, minZ + altoZ * 0.44f));

            CalcularPesos(minZ, altoZ, centroX, anchoX);

            Modelo = new ModeloObj3D();
            Modelo.Vertices.Clear();
            Modelo.Vertices.AddRange(_verticesBase);

            Modelo.Caras.Clear();
            Modelo.Caras.AddRange(modeloBase.Caras);
        }

        private void CalcularPesos(float minZ, float altoZ, float centroX, float anchoX)
        {
            float umbralLateral = Math.Max(0.5f, anchoX * 0.18f);

            for (int i = 0; i < _verticesBase.Length; i++)
            {
                Vector3 v = _verticesBase[i];
                float h = Math.Clamp((v.Z - minZ) / altoZ, 0f, 1f);
                float dx = v.X - centroX;

                float wPierna = 1f - SmoothStep(0.35f, 0.50f, h);
                float wTorso = SmoothStep(0.42f, 0.56f, h) * (1f - SmoothStep(0.72f, 0.84f, h));
                float wCabeza = SmoothStep(0.75f, 0.86f, h);
                float wPelvis = MathF.Exp(-MathF.Pow((h - 0.46f) / 0.10f, 2f)) * 0.40f;

                float ladoIzq = SmoothStep(-umbralLateral * 0.25f, -umbralLateral * 1.4f, dx);
                float ladoDer = SmoothStep(umbralLateral * 0.25f, umbralLateral * 1.4f, dx);

                float franjaBrazo = SmoothStep(0.46f, 0.62f, h) * (1f - SmoothStep(0.76f, 0.88f, h));
                float wBrazoIzq = franjaBrazo * ladoIzq * 0.80f;
                float wBrazoDer = franjaBrazo * ladoDer * 0.80f;

                float wPiernaIzq = wPierna * (0.30f + 0.70f * ladoIzq);
                float wPiernaDer = wPierna * (0.30f + 0.70f * ladoDer);

                float pPelvis = wPelvis;
                float pTorso = wTorso * (1f - 0.30f * (wBrazoIzq + wBrazoDer));
                float pCabeza = wCabeza;

                float suma = pPelvis + pTorso + pCabeza + wBrazoIzq + wBrazoDer + wPiernaIzq + wPiernaDer;
                if (suma <= 0.0001f)
                {
                    _pesos[i] = new PesosHueso { Torso = 1f };
                    continue;
                }

                float inv = 1f / suma;
                _pesos[i] = new PesosHueso
                {
                    Pelvis = pPelvis * inv,
                    Torso = pTorso * inv,
                    Cabeza = pCabeza * inv,
                    BrazoIzq = wBrazoIzq * inv,
                    BrazoDer = wBrazoDer * inv,
                    PiernaIzq = wPiernaIzq * inv,
                    PiernaDer = wPiernaDer * inv
                };
            }
        }

        public void Actualizar(float deltaTime, float factorVelocidad, bool evadiendo = false, bool atacando = false)
        {
            if (deltaTime <= 0f || _verticesBase.Length == 0)
                return;

            float velObj = Math.Clamp(factorVelocidad, 0f, 1.25f);
            float dashObj = evadiendo ? 1f : 0f;
            float ataqueObj = atacando ? 1f : 0f;

            float suavizado = 1f - MathF.Exp(-11f * deltaTime);
            _velSuave += (velObj - _velSuave) * suavizado;
            _dashSuave += (dashObj - _dashSuave) * suavizado;
            _ataqueSuave += (ataqueObj - _ataqueSuave) * suavizado;

            float mov = Math.Clamp(_velSuave, 0f, 1f);
            _tiempoRespiro += deltaTime * 2.1f;
            _cicloPaso += deltaTime * (1.8f + mov * 9.5f);

            float senPaso = MathF.Sin(_cicloPaso);
            float cosPaso = MathF.Cos(_cicloPaso);
            float respira = MathF.Sin(_tiempoRespiro);

            // Postura atlética / sigilo del cyber-ninja
            float rebotePelvis = MathF.Abs(senPaso) * 1.9f * mov;
            float respiroPecho = respira * (0.45f * (1f - 0.65f * mov));
            float agacheDash = -3.0f * _dashSuave;

            // 1. Pelvis (raíz)
            Vector3 trasPelvis = new Vector3(
                cosPaso * 0.8f * mov,
                mov * 1.2f + _dashSuave * 1.8f,
                rebotePelvis + respiroPecho * 0.5f + agacheDash);

            float pitchPelvis = mov * 0.08f + _dashSuave * 0.16f + _ataqueSuave * 0.10f;
            float rollPelvis = cosPaso * 0.04f * mov;
            float yawPelvis = senPaso * 0.10f * mov + _ataqueSuave * 0.18f;

            _huesos[(int)HuesoId.Pelvis].MatrizLocal =
                CrearMatrizLocal(_huesos[(int)HuesoId.Pelvis].Pivote, trasPelvis, pitchPelvis, rollPelvis, yawPelvis);

            // 2. Torso (relativo a Pelvis)
            float pitchTorso = mov * 0.14f + _dashSuave * 0.22f + _ataqueSuave * 0.18f + respira * 0.025f;
            float yawTorso = -senPaso * 0.16f * mov + _ataqueSuave * 0.30f;
            _huesos[(int)HuesoId.Torso].MatrizLocal =
                CrearMatrizLocal(_huesos[(int)HuesoId.Torso].Pivote, new Vector3(0f, 0f, respiroPecho * 0.4f), pitchTorso, 0f, yawTorso);

            // 3. Cabeza (relativa a Torso, compensa ligeramente el cabeceo)
            _huesos[(int)HuesoId.Cabeza].MatrizLocal =
                CrearMatrizLocal(_huesos[(int)HuesoId.Cabeza].Pivote, Vector3.Zero, -pitchTorso * 0.35f, 0f, -yawTorso * 0.35f);

            // 4. Brazos (relativos a Torso: balanceo alterno + guardia/ataque)
            float balanceoBrazo = senPaso * 0.34f * mov;
            _huesos[(int)HuesoId.BrazoIzq].MatrizLocal =
                CrearMatrizLocal(_huesos[(int)HuesoId.BrazoIzq].Pivote, Vector3.Zero, balanceoBrazo - 0.12f * mov, 0.06f, 0f);

            _huesos[(int)HuesoId.BrazoDer].MatrizLocal =
                CrearMatrizLocal(_huesos[(int)HuesoId.BrazoDer].Pivote, Vector3.Zero, -balanceoBrazo - _ataqueSuave * 0.75f, -0.06f, _ataqueSuave * 0.25f);

            // 5. Piernas (relativas a Pelvis: zancada opuesta)
            float zancada = senPaso * 0.42f * mov + _dashSuave * 0.30f;
            _huesos[(int)HuesoId.PiernaIzq].MatrizLocal =
                CrearMatrizLocal(_huesos[(int)HuesoId.PiernaIzq].Pivote, Vector3.Zero, zancada, 0f, 0f);

            _huesos[(int)HuesoId.PiernaDer].MatrizLocal =
                CrearMatrizLocal(_huesos[(int)HuesoId.PiernaDer].Pivote, Vector3.Zero, -zancada, 0f, 0f);

            // Propagar jerarquía Padre -> Hijo
            for (int i = 0; i < _huesos.Length; i++)
            {
                Hueso3D h = _huesos[i];
                h.MatrizGlobal = h.IndicePadre >= 0
                    ? h.MatrizLocal * _huesos[h.IndicePadre].MatrizGlobal
                    : h.MatrizLocal;
            }

            // Aplicar skinning ponderado a cada vértice base
            for (int i = 0; i < _verticesBase.Length; i++)
            {
                Vector3 vBase = _verticesBase[i];
                PesosHueso w = _pesos[i];

                Vector3 final = Vector3.Zero;
                if (w.Pelvis > 0.0001f) final += Vector3.Transform(vBase, _huesos[(int)HuesoId.Pelvis].MatrizGlobal) * w.Pelvis;
                if (w.Torso > 0.0001f) final += Vector3.Transform(vBase, _huesos[(int)HuesoId.Torso].MatrizGlobal) * w.Torso;
                if (w.Cabeza > 0.0001f) final += Vector3.Transform(vBase, _huesos[(int)HuesoId.Cabeza].MatrizGlobal) * w.Cabeza;
                if (w.BrazoIzq > 0.0001f) final += Vector3.Transform(vBase, _huesos[(int)HuesoId.BrazoIzq].MatrizGlobal) * w.BrazoIzq;
                if (w.BrazoDer > 0.0001f) final += Vector3.Transform(vBase, _huesos[(int)HuesoId.BrazoDer].MatrizGlobal) * w.BrazoDer;
                if (w.PiernaIzq > 0.0001f) final += Vector3.Transform(vBase, _huesos[(int)HuesoId.PiernaIzq].MatrizGlobal) * w.PiernaIzq;
                if (w.PiernaDer > 0.0001f) final += Vector3.Transform(vBase, _huesos[(int)HuesoId.PiernaDer].MatrizGlobal) * w.PiernaDer;

                Modelo.Vertices[i] = final;
            }
        }

        private static Matrix4x4 CrearMatrizLocal(
            Vector3 pivote,
            Vector3 traslacionLocal,
            float rotX,
            float rotY,
            float rotZ)
        {
            return Matrix4x4.CreateTranslation(-pivote) *
                   Matrix4x4.CreateFromYawPitchRoll(rotZ, rotX, rotY) *
                   Matrix4x4.CreateTranslation(pivote + traslacionLocal);
        }

        private static float SmoothStep(float edge0, float edge1, float x)
        {
            if (MathF.Abs(edge1 - edge0) < 0.0001f)
                return x >= edge1 ? 1f : 0f;

            float t = Math.Clamp((x - edge0) / (edge1 - edge0), 0f, 1f);
            return t * t * (3f - 2f * t);
        }
    }
}