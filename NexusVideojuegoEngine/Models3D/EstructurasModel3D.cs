#nullable enable
using System.Drawing;

namespace NexusVideojuegoEngine.Models3D
{
    public enum TemaEstacion
    {
        ObsidianaNeon,
        CrioLaboratorio,
        ReactorSolar,
        SectorInfestado
    }

    public static class EstructurasModel3D
    {
        private static void ObtenerPaleta(
            TemaEstacion tema,
            Color? colorNeonPersonalizado,
            out Color baseOscura,
            out Color blindaje,
            out Color titanio,
            out Color aceroBisel,
            out Color neon,
            out Color nucleo)
        {
            switch (tema)
            {
                case TemaEstacion.CrioLaboratorio:
                    baseOscura = Color.FromArgb(22, 32, 46);
                    blindaje = Color.FromArgb(44, 62, 84);
                    titanio = Color.FromArgb(78, 102, 128);
                    aceroBisel = Color.FromArgb(115, 145, 175);
                    neon = colorNeonPersonalizado ?? Color.FromArgb(0, 225, 255);
                    nucleo = Color.FromArgb(170, 245, 255);
                    break;

                case TemaEstacion.ReactorSolar:
                    baseOscura = Color.FromArgb(28, 24, 20);
                    blindaje = Color.FromArgb(52, 46, 38);
                    titanio = Color.FromArgb(88, 76, 58);
                    aceroBisel = Color.FromArgb(130, 112, 78);
                    neon = colorNeonPersonalizado ?? Color.FromArgb(255, 165, 20);
                    nucleo = Color.FromArgb(255, 220, 120);
                    break;

                case TemaEstacion.SectorInfestado:
                    baseOscura = Color.FromArgb(28, 18, 22);
                    blindaje = Color.FromArgb(64, 24, 32);
                    titanio = Color.FromArgb(96, 34, 44);
                    aceroBisel = Color.FromArgb(155, 142, 124); // Hueso calcificado
                    neon = colorNeonPersonalizado ?? Color.FromArgb(255, 45, 75);
                    nucleo = Color.FromArgb(255, 130, 90);
                    break;

                default: // ObsidianaNeon
                    baseOscura = Color.FromArgb(20, 24, 34);
                    blindaje = Color.FromArgb(34, 40, 52);
                    titanio = Color.FromArgb(56, 65, 82);
                    aceroBisel = Color.FromArgb(76, 86, 106);
                    neon = colorNeonPersonalizado ?? Color.FromArgb(255, 24, 52);
                    nucleo = Color.FromArgb(255, 95, 115);
                    break;
            }
        }

        public static ModeloObj3D CrearBarricadaTactica(TemaEstacion tema = TemaEstacion.ObsidianaNeon, Color? neonCustom = null)
        {
            ObtenerPaleta(tema, neonCustom, out var baseOscura, out var blindaje, out var titanio, out var aceroBisel, out var neon, out var nucleo);
            var m = new ModeloObj3D();

            m.AgregarPlacaBiselada(0f, 0f, 8f, 36f, 92f, 16f, 0f, 0f, 0f, baseOscura, blindaje, TipoMaterial3D.BlindajeCarbono);
            m.AgregarCajaRotada(4f, -24f, 24f, 12f, 40f, 20f, 0f, -18f, 0f, titanio, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCajaRotada(4f, 24f, 24f, 12f, 40f, 20f, 0f, -18f, 0f, titanio, false, TipoMaterial3D.MetalTitanio);
            m.AgregarPlacaBiselada(6f, 0f, 25f, 14f, 16f, 22f, 0f, -14f, 0f, blindaje, aceroBisel, TipoMaterial3D.MetalTitanio);

            m.AgregarCajaRotada(10.2f, -24f, 29f, 2.2f, 36f, 2.2f, 0f, -18f, 0f, neon, true);
            m.AgregarCajaRotada(10.2f, 24f, 29f, 2.2f, 36f, 2.2f, 0f, -18f, 0f, neon, true);
            m.AgregarOctaedro(13.2f, 0f, 25f, 1.4f, 3.2f, 4.5f, nucleo, true);

            m.AgregarCilindroRotado(-9f, -28f, 18f, 2.2f, 2.2f, 1.8f, 1.8f, 22f, 6, 0f, 28f, 0f, aceroBisel, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCilindroRotado(-9f, 28f, 18f, 2.2f, 2.2f, 1.8f, 1.8f, 22f, 6, 0f, 28f, 0f, aceroBisel, false, TipoMaterial3D.MetalTitanio);

            // Crecimiento orgánico si el tema es SectorInfestado
            if (tema == TemaEstacion.SectorInfestado)
            {
                m.AgregarPiramide(2f, -34f, 28f, 44f, 3f, 3f, aceroBisel);
                m.AgregarPiramide(2f, 34f, 28f, 44f, 3f, 3f, aceroBisel);
            }

            return m;
        }

        public static ModeloObj3D CrearColumnaEstacion(TemaEstacion tema = TemaEstacion.ObsidianaNeon, Color? neonCustom = null)
        {
            ObtenerPaleta(tema, neonCustom, out var baseOscura, out var blindaje, out var titanio, out var aceroBisel, out var neon, out _);
            var m = new ModeloObj3D();

            m.AgregarPlacaBiselada(0f, 0f, 7f, 68f, 68f, 14f, 0f, 0f, 0f, blindaje, titanio, TipoMaterial3D.MetalTitanio);
            m.AgregarPlacaBiselada(0f, 0f, 18f, 56f, 56f, 8f, 0f, 0f, 0f, baseOscura, blindaje, TipoMaterial3D.BlindajeCarbono);
            m.AgregarCilindroRotado(0f, 0f, 96f, 23f, 23f, 21f, 21f, 152f, 8, 0f, 0f, 22.5f, baseOscura, false, TipoMaterial3D.BlindajeCarbono);

            m.AgregarCaja(23f, 0f, 96f, 6f, 12f, 148f, titanio, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCaja(-23f, 0f, 96f, 6f, 12f, 148f, titanio, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCaja(0f, 23f, 96f, 12f, 6f, 148f, titanio, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCaja(0f, -23f, 96f, 12f, 6f, 148f, titanio, false, TipoMaterial3D.MetalTitanio);

            m.AgregarCaja(26.2f, 0f, 96f, 1.6f, 4.2f, 136f, neon, true);
            m.AgregarCaja(-26.2f, 0f, 96f, 1.6f, 4.2f, 136f, neon, true);
            m.AgregarCaja(0f, 26.2f, 96f, 4.2f, 1.6f, 136f, neon, true);
            m.AgregarCaja(0f, -26.2f, 96f, 4.2f, 1.6f, 136f, neon, true);

            m.AgregarPlacaBiselada(0f, 0f, 178f, 72f, 72f, 16f, 0f, 0f, 0f, titanio, aceroBisel, TipoMaterial3D.MetalTitanio);

            if (tema == TemaEstacion.SectorInfestado)
            {
                m.AgregarEsferaLowPoly(16f, 16f, 55f, 14f, 14f, 18f, blindaje, false, TipoMaterial3D.QuitinaHumeda);
                m.AgregarPiramide(22f, 22f, 62f, 92f, 4f, 4f, aceroBisel);
            }

            return m;
        }

        public static ModeloObj3D CrearMuroPerimetral(TemaEstacion tema = TemaEstacion.ObsidianaNeon, Color? neonCustom = null)
        {
            ObtenerPaleta(tema, neonCustom, out var baseOscura, out var blindaje, out var titanio, out var aceroBisel, out var neon, out var nucleo);
            var m = new ModeloObj3D();

            m.AgregarCaja(0f, 0f, 68f, 34f, 200f, 136f, baseOscura, false, TipoMaterial3D.BlindajeCarbono);
            m.AgregarCajaRotada(17f, 0f, 12f, 10f, 198f, 24f, 0f, -16f, 0f, blindaje, false, TipoMaterial3D.BlindajeCarbono);
            m.AgregarCajaRotada(-17f, 0f, 12f, 10f, 198f, 24f, 0f, 16f, 0f, blindaje, false, TipoMaterial3D.BlindajeCarbono);

            float[] posicionesY = { -94f, 0f, 94f };
            for (int i = 0; i < posicionesY.Length; i++)
            {
                m.AgregarCaja(0f, posicionesY[i], 70f, 42f, 10f, 132f, titanio, false, TipoMaterial3D.MetalTitanio);
            }

            m.AgregarPlacaBiselada(0f, 0f, 138f, 46f, 200f, 10f, 0f, 0f, 0f, titanio, aceroBisel, TipoMaterial3D.MetalTitanio);

            m.AgregarCaja(18.2f, 0f, 30f, 1.8f, 194f, 2.8f, neon, true);
            m.AgregarCaja(-18.2f, 0f, 30f, 1.8f, 194f, 2.8f, neon, true);
            m.AgregarCaja(18.2f, 0f, 112f, 1.8f, 194f, 2.8f, neon, true);
            m.AgregarCaja(-18.2f, 0f, 112f, 1.8f, 194f, 2.8f, neon, true);

            m.AgregarCaja(21.5f, 0f, 72f, 1.5f, 3.5f, 42f, nucleo, true);
            m.AgregarCaja(-21.5f, 0f, 72f, 1.5f, 3.5f, 42f, nucleo, true);

            return m;
        }

        public static ModeloObj3D CrearReactorContencion(TemaEstacion tema = TemaEstacion.ObsidianaNeon, Color? neonCustom = null)
        {
            ObtenerPaleta(tema, neonCustom, out var baseOscura, out var blindaje, out var titanio, out var aceroBisel, out var neon, out var nucleo);
            var m = new ModeloObj3D();

            m.AgregarPlacaBiselada(0f, 0f, 9f, 70f, 70f, 18f, 0f, 0f, 0f, blindaje, titanio, TipoMaterial3D.MetalTitanio);
            m.AgregarCilindroRotado(0f, 0f, 23f, 26f, 26f, 24f, 24f, 10f, 8, 0f, 0f, 22.5f, baseOscura, false, TipoMaterial3D.BlindajeCarbono);

            m.AgregarCilindroRotado(0f, 0f, 78f, 14f, 14f, 14f, 14f, 98f, 8, 0f, 0f, 0f, neon, true);
            m.AgregarCilindroRotado(0f, 0f, 78f, 8f, 8f, 8f, 8f, 92f, 8, 0f, 0f, 22.5f, nucleo, true);

            m.AgregarCilindroRotado(0f, 0f, 52f, 21f, 21f, 21f, 21f, 6f, 8, 0f, 0f, 22.5f, titanio, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCilindroRotado(0f, 0f, 104f, 21f, 21f, 21f, 21f, 6f, 8, 0f, 0f, 22.5f, titanio, false, TipoMaterial3D.MetalTitanio);

            float d = 22f;
            m.AgregarCaja(d, d, 78f, 7f, 7f, 118f, titanio, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCaja(-d, d, 78f, 7f, 7f, 118f, titanio, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCaja(d, -d, 78f, 7f, 7f, 118f, titanio, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCaja(-d, -d, 78f, 7f, 7f, 118f, titanio, false, TipoMaterial3D.MetalTitanio);

            m.AgregarPlacaBiselada(0f, 0f, 142f, 66f, 66f, 16f, 0f, 0f, 0f, titanio, aceroBisel, TipoMaterial3D.MetalTitanio);
            m.AgregarOctaedro(0f, 0f, 155f, 12f, 12f, 8f, neon, true);

            return m;
        }

        public static ModeloObj3D CrearArcoTechoEstacion(TemaEstacion tema = TemaEstacion.ObsidianaNeon, Color? neonCustom = null)
        {
            ObtenerPaleta(tema, neonCustom, out var baseOscura, out var blindaje, out var titanio, out _, out var neon, out _);
            var m = new ModeloObj3D();

            // Segmentado en 5 tramos para evitar clipping detrás de la cámara
            for (int tramo = -2; tramo <= 2; tramo++)
            {
                float cy = tramo * 232f;
                m.AgregarCaja(0f, cy, 244f, 34f, 232f, 20f, baseOscura, false, TipoMaterial3D.MetalTitanio);
                m.AgregarCaja(0f, cy, 230f, 20f, 224f, 8f, titanio, false, TipoMaterial3D.MetalTitanio);
            }

            m.AgregarCajaRotada(0f, -510f, 208f, 22f, 82f, 14f, 36f, 0f, 0f, titanio, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCajaRotada(0f, 510f, 208f, 22f, 82f, 14f, -36f, 0f, 0f, titanio, false, TipoMaterial3D.MetalTitanio);

            float[] nodosY = { -360f, -180f, 0f, 180f, 360f };
            for (int i = 0; i < nodosY.Length; i++)
            {
                m.AgregarCaja(0f, nodosY[i], 236f, 44f, 14f, 22f, blindaje, false, TipoMaterial3D.BlindajeCarbono);
            }

            m.AgregarCaja(0f, -270f, 225f, 6f, 130f, 2.5f, neon, true);
            m.AgregarCaja(0f, 0f, 225f, 6f, 130f, 2.5f, neon, true);
            m.AgregarCaja(0f, 270f, 225f, 6f, 130f, 2.5f, neon, true);

            return m;
        }
    }
}