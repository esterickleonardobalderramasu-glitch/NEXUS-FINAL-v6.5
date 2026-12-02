#nullable enable
using System.Drawing;

namespace NexusVideojuegoEngine.Models3D
{
    public static class EnemigosModel3D
    {
        private static readonly Color QuitinaOscura = Color.FromArgb(34, 26, 30);
        private static readonly Color CarneCarmesi = Color.FromArgb(146, 26, 38);
        private static readonly Color TendonOscuro = Color.FromArgb(104, 20, 30);
        private static readonly Color PielMutada = Color.FromArgb(124, 110, 106);
        private static readonly Color HuesoCalcificado = Color.FromArgb(196, 186, 166);
        private static readonly Color SacoEsporas = Color.FromArgb(164, 134, 116);

        public static ModeloObj3D CrearInfestadoAcechador()
        {
            var m = new ModeloObj3D();

            // 1. Extremidades inferiores musculosas
            m.AgregarCilindroRotado(-1.5f, -5.2f, 7.5f, 2.0f, 2.0f, 2.6f, 2.6f, 14.0f, 8, 0f, -14f, 0f, PielMutada, false, TipoMaterial3D.CarneVisceral);
            m.AgregarCilindroRotado(-1.5f, 5.2f, 7.5f, 2.0f, 2.0f, 2.6f, 2.6f, 14.0f, 8, 0f, -14f, 0f, PielMutada, false, TipoMaterial3D.CarneVisceral);
            m.AgregarCaja(1.5f, -5.2f, 1.8f, 6.8f, 3.8f, 3.2f, QuitinaOscura, false, TipoMaterial3D.QuitinaHumeda);
            m.AgregarCaja(1.5f, 5.2f, 1.8f, 6.8f, 3.8f, 3.2f, QuitinaOscura, false, TipoMaterial3D.QuitinaHumeda);

            // 2. Torso retorcido de musculatura carmesí + caparazón húmedo dorsal
            m.AgregarCilindroRotado(2.5f, 0f, 22.0f, 5.2f, 6.5f, 6.2f, 7.5f, 15.0f, 10, 0f, 22f, 0f, CarneCarmesi, false, TipoMaterial3D.CarneVisceral);
            m.AgregarEsferaLowPoly(-1.8f, -1.5f, 27.5f, 6.8f, 7.8f, 7.2f, QuitinaOscura, false, TipoMaterial3D.QuitinaHumeda);
            m.AgregarPiramide(-4.5f, -2.5f, 28.0f, 37.5f, 2.2f, 2.4f, HuesoCalcificado);
            m.AgregarPiramide(-5.2f, 2.2f, 25.0f, 33.5f, 1.8f, 2.0f, HuesoCalcificado);

            // 3. Cabeza quitinosa sin ojos + tentáculos cilíndricos
            m.AgregarEsferaLowPoly(8.2f, 0.5f, 30.5f, 5.4f, 4.6f, 4.8f, QuitinaOscura, false, TipoMaterial3D.QuitinaHumeda);
            m.AgregarCilindroRotado(10.8f, -1.5f, 26.2f, 0.4f, 0.4f, 0.9f, 0.9f, 6.8f, 8, 12f, 18f, 0f, TendonOscuro, false, TipoMaterial3D.CarneVisceral);
            m.AgregarCilindroRotado(11.2f, 1.2f, 25.8f, 0.4f, 0.4f, 0.9f, 0.9f, 7.4f, 8, -10f, 22f, 0f, CarneCarmesi, false, TipoMaterial3D.CarneVisceral);
            m.AgregarCilindroRotado(10.2f, 0.0f, 25.5f, 0.4f, 0.4f, 0.8f, 0.8f, 6.2f, 8, 0f, 14f, 0f, TendonOscuro, false, TipoMaterial3D.CarneVisceral);

            // 4. Brazo derecho mutado en guadaña ósea
            m.AgregarCilindroRotado(4.5f, -9.2f, 24.5f, 2.2f, 2.2f, 2.8f, 2.8f, 9.5f, 8, 0f, 72f, -15f, CarneCarmesi, false, TipoMaterial3D.CarneVisceral);
            m.AgregarCajaRotada(11.5f, -11.0f, 20.5f, 11.5f, 2.2f, 3.4f, 0f, 28f, -10f, HuesoCalcificado, false, TipoMaterial3D.HuesoCalcificado);
            m.AgregarPiramide(16.8f, -11.8f, 19.5f, 12.0f, 2.0f, 1.4f, HuesoCalcificado);

            // 5. Brazo izquierdo con garra orgánica
            m.AgregarCilindroRotado(4.0f, 8.8f, 23.0f, 1.8f, 1.8f, 2.3f, 2.3f, 8.5f, 8, 0f, 65f, 12f, PielMutada, false, TipoMaterial3D.CarneVisceral);
            m.AgregarPiramide(9.2f, 9.5f, 20.5f, 14.5f, 1.5f, 1.5f, HuesoCalcificado);

            return m;
        }

        public static ModeloObj3D CrearInfestadoCazador()
        {
            var m = new ModeloObj3D();

            // 1. Cuerpo cuadrúpedo alargado + placas de quitina brillante
            m.AgregarCilindroRotado(0f, 0f, 13.5f, 5.5f, 6.2f, 6.4f, 6.8f, 26.0f, 10, 0f, 84f, 0f, CarneCarmesi, false, TipoMaterial3D.CarneVisceral);
            m.AgregarEsferaLowPoly(4.5f, 0f, 16.5f, 11.0f, 7.6f, 6.5f, QuitinaOscura, false, TipoMaterial3D.QuitinaHumeda);
            m.AgregarEsferaLowPoly(-6.5f, 0f, 15.0f, 9.5f, 6.6f, 5.8f, QuitinaOscura, false, TipoMaterial3D.QuitinaHumeda);

            // 2. Cresta dorsal de espinas óseas + zarcillos traseros
            for (int i = 0; i < 4; i++)
            {
                float xPos = 8.0f - i * 5.2f;
                float altura = 25.5f - i * 1.4f;
                m.AgregarPiramide(xPos, 0f, 18.0f, altura, 1.8f, 1.5f, HuesoCalcificado);
            }
            m.AgregarCilindroRotado(-14.5f, -1.8f, 14.0f, 0.35f, 0.35f, 0.85f, 0.85f, 8.5f, 8, 0f, 72f, -16f, TendonOscuro, false, TipoMaterial3D.CarneVisceral);
            m.AgregarCilindroRotado(-14.5f, 1.8f, 14.0f, 0.35f, 0.35f, 0.85f, 0.85f, 8.5f, 8, 0f, 72f, 16f, TendonOscuro, false, TipoMaterial3D.CarneVisceral);

            // 3. Cabeza acorazada + mandíbula partida y colmillos
            m.AgregarEsferaLowPoly(14.5f, 0f, 13.0f, 6.5f, 5.6f, 5.2f, QuitinaOscura, false, TipoMaterial3D.QuitinaHumeda);
            m.AgregarPiramide(19.2f, -2.2f, 11.5f, 8.5f, 1.4f, 1.2f, HuesoCalcificado);
            m.AgregarPiramide(19.2f, 2.2f, 11.5f, 8.5f, 1.4f, 1.2f, HuesoCalcificado);

            // 4. Cuatro patas musculosas
            m.AgregarCilindroRotado(8.5f, -8.2f, 7.5f, 1.8f, 1.8f, 2.4f, 2.4f, 12.5f, 8, -12f, 16f, 0f, PielMutada, false, TipoMaterial3D.CarneVisceral);
            m.AgregarCilindroRotado(8.5f, 8.2f, 7.5f, 1.8f, 1.8f, 2.4f, 2.4f, 12.5f, 8, 12f, 16f, 0f, PielMutada, false, TipoMaterial3D.CarneVisceral);
            m.AgregarCilindroRotado(-9.5f, -7.8f, 7.5f, 2.0f, 2.0f, 2.6f, 2.6f, 12.5f, 8, -10f, -18f, 0f, CarneCarmesi, false, TipoMaterial3D.CarneVisceral);
            m.AgregarCilindroRotado(-9.5f, 7.8f, 7.5f, 2.0f, 2.0f, 2.6f, 2.6f, 12.5f, 8, 10f, -18f, 0f, CarneCarmesi, false, TipoMaterial3D.CarneVisceral);

            return m;
        }

        public static ModeloObj3D CrearInfestadoBruto()
        {
            var m = new ModeloObj3D();

            // 1. Piernas gruesas musculosas
            m.AgregarCilindroRotado(0f, -8.5f, 11.0f, 4.0f, 4.0f, 4.8f, 4.8f, 21.0f, 10, 0f, 0f, 0f, PielMutada, false, TipoMaterial3D.CarneVisceral);
            m.AgregarCilindroRotado(0f, 8.5f, 11.0f, 4.0f, 4.0f, 4.8f, 4.8f, 21.0f, 10, 0f, 0f, 0f, PielMutada, false, TipoMaterial3D.CarneVisceral);
            m.AgregarCaja(2.2f, -8.5f, 3.0f, 11.0f, 8.2f, 6.0f, QuitinaOscura, false, TipoMaterial3D.QuitinaHumeda);
            m.AgregarCaja(2.2f, 8.5f, 3.0f, 11.0f, 8.2f, 6.0f, QuitinaOscura, false, TipoMaterial3D.QuitinaHumeda);

            // 2. Torso masivo abotargado + coraza quitinosa + sacos de esporas
            m.AgregarEsferaLowPoly(1.5f, 0f, 33.0f, 11.5f, 13.5f, 13.5f, CarneCarmesi, false, TipoMaterial3D.CarneVisceral);
            m.AgregarEsferaLowPoly(0f, 0f, 38.0f, 12.8f, 14.8f, 13.2f, QuitinaOscura, false, TipoMaterial3D.QuitinaHumeda);

            m.AgregarEsferaLowPoly(-5.5f, -9.5f, 46.5f, 6.2f, 6.2f, 6.2f, SacoEsporas, false, TipoMaterial3D.CarneVisceral);
            m.AgregarEsferaLowPoly(-6.5f, 8.0f, 44.0f, 5.5f, 5.5f, 5.5f, SacoEsporas, false, TipoMaterial3D.CarneVisceral);
            m.AgregarEsferaLowPoly(-8.5f, -2.0f, 37.5f, 5.8f, 6.8f, 6.2f, TendonOscuro, false, TipoMaterial3D.CarneVisceral);

            m.AgregarPiramide(-2.5f, -11.0f, 46.0f, 58.0f, 3.0f, 3.0f, HuesoCalcificado);
            m.AgregarPiramide(-2.5f, 11.0f, 46.0f, 56.0f, 2.8f, 2.8f, HuesoCalcificado);

            // 3. Cabeza hundida + tentáculos viscerales cilíndricos
            m.AgregarEsferaLowPoly(10.5f, 0f, 42.5f, 6.8f, 6.8f, 6.2f, QuitinaOscura, false, TipoMaterial3D.QuitinaHumeda);
            m.AgregarPiramide(14.5f, -3.2f, 43.0f, 49.5f, 1.8f, 1.8f, HuesoCalcificado);
            m.AgregarPiramide(14.5f, 3.2f, 43.0f, 49.5f, 1.8f, 1.8f, HuesoCalcificado);

            for (int i = -2; i <= 2; i++)
            {
                float yOff = i * 2.4f;
                float largo = 12.0f + (i % 2 == 0 ? 3.5f : 0f);
                m.AgregarCilindroRotado(12.2f, yOff, 32.0f, 0.5f, 0.5f, 1.0f, 1.0f, largo, 8, i * 5f, 10f, 0f, TendonOscuro, false, TipoMaterial3D.CarneVisceral);
            }

            // 4. Brazo derecho hipertrofiado (Maza gigante de hueso y quitina húmeda)
            m.AgregarCilindroRotado(3.5f, -16.5f, 32.0f, 5.2f, 4.8f, 6.0f, 5.5f, 16.0f, 10, -12f, 14f, 0f, CarneCarmesi, false, TipoMaterial3D.CarneVisceral);
            m.AgregarEsferaLowPoly(8.5f, -18.5f, 17.5f, 8.8f, 8.2f, 10.5f, QuitinaOscura, false, TipoMaterial3D.QuitinaHumeda);
            m.AgregarEsferaLowPoly(11.0f, -19.5f, 13.0f, 6.5f, 6.5f, 6.5f, SacoEsporas, false, TipoMaterial3D.CarneVisceral);
            m.AgregarPiramide(14.0f, -18.5f, 14.0f, 6.0f, 2.6f, 2.6f, HuesoCalcificado);
            m.AgregarPiramide(9.5f, -23.5f, 16.0f, 8.0f, 2.2f, 2.2f, HuesoCalcificado);

            // 5. Brazo izquierdo mutado con garras largas
            m.AgregarCilindroRotado(3.0f, 15.5f, 30.0f, 3.8f, 3.5f, 4.5f, 4.2f, 18.0f, 10, 14f, 18f, 0f, PielMutada, false, TipoMaterial3D.CarneVisceral);
            m.AgregarPiramide(7.5f, 17.5f, 20.0f, 10.5f, 2.2f, 2.2f, HuesoCalcificado);
            m.AgregarPiramide(9.5f, 15.5f, 20.5f, 11.5f, 1.8f, 1.8f, HuesoCalcificado);

            return m;
        }
    }
}