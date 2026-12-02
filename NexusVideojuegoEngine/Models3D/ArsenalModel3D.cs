#nullable enable
using System.Drawing;

namespace NexusVideojuegoEngine.Models3D
{
    public static class ArsenalModel3D
    {
        public static ModeloObj3D CrearCarabinaBullpup()
        {
            var m = new ModeloObj3D();

            Color negroCarbono = Color.FromArgb(26, 30, 38);
            Color grisTactico = Color.FromArgb(46, 52, 66);
            Color titanioOscuro = Color.FromArgb(72, 80, 96);
            Color rojoNeon = Color.FromArgb(255, 24, 52);
            Color nucleoCarmesi = Color.FromArgb(255, 115, 135);

            // 1. Culata trasera y cargador Bullpup
            m.AgregarPlacaBiselada(-10.5f, 0f, 1.0f, 6.5f, 2.8f, 5.2f, 0f, 0f, 0f, negroCarbono, grisTactico);
            m.AgregarCajaRotada(-6.5f, 0f, -2.6f, 4.4f, 2.6f, 5.0f, 0f, -14f, 0f, grisTactico, false, TipoMaterial3D.BlindajeCarbono);
            m.AgregarCajaRotada(-6.5f, 0f, -2.6f, 2.4f, 3.0f, 3.4f, 0f, -14f, 0f, rojoNeon, true);

            // 2. Cuerpo central receptor
            m.AgregarPlacaBiselada(-1.5f, 0f, 1.2f, 13.5f, 3.6f, 4.8f, 0f, 0f, 0f, negroCarbono, grisTactico);
            m.AgregarCajaRotada(0.5f, 0f, -2.5f, 3.0f, 2.4f, 4.4f, 0f, 15f, 0f, grisTactico, false, TipoMaterial3D.BlindajeCarbono);

            // 3. Cámara cilíndrica de plasma rojo neón con núcleo brillante
            m.AgregarCilindroRotado(3.8f, 0f, 1.2f, 1.8f, 1.8f, 1.8f, 1.8f, 7.2f, 10, 0f, 90f, 0f, rojoNeon, true);
            m.AgregarCilindroRotado(3.8f, 0f, 1.2f, 1.1f, 1.1f, 1.1f, 1.1f, 5.4f, 10, 0f, 90f, 0f, nucleoCarmesi, true);

            // 4. Riel superior táctico + Mira holográfica
            m.AgregarCaja(-0.5f, 0f, 4.2f, 15.0f, 2.2f, 1.3f, titanioOscuro, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCaja(-1.5f, 0f, 5.6f, 4.2f, 2.4f, 1.8f, grisTactico, false, TipoMaterial3D.BlindajeCarbono);
            m.AgregarCaja(-1.5f, 0f, 5.7f, 1.8f, 1.6f, 1.2f, nucleoCarmesi, true);

            // 5. Guardamanos y cañón cilíndrico con freno de boca
            m.AgregarPlacaBiselada(9.5f, 0f, 1.2f, 9.0f, 3.2f, 3.8f, 0f, 0f, 0f, grisTactico, titanioOscuro);
            m.AgregarCilindroRotado(15.0f, 0f, 1.4f, 1.1f, 1.1f, 1.1f, 1.1f, 3.8f, 10, 0f, 90f, 0f, titanioOscuro, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCilindroRotado(16.9f, 0f, 1.4f, 0.75f, 0.75f, 0.75f, 0.75f, 0.8f, 10, 0f, 90f, 0f, nucleoCarmesi, true);

            return m;
        }

        public static ModeloObj3D CrearGranadaEsfericaNeon()
        {
            var m = new ModeloObj3D();

            Color negroCarbono = Color.FromArgb(26, 30, 40);
            Color titanioOscuro = Color.FromArgb(64, 72, 88);
            Color rojoNeon = Color.FromArgb(255, 24, 52);
            Color nucleoCarmesi = Color.FromArgb(255, 115, 135);

            m.AgregarEsferaLowPoly(0f, 0f, 0f, 5.2f, 5.2f, 5.2f, negroCarbono, false, TipoMaterial3D.BlindajeCarbono);
            m.AgregarEsferaLowPoly(0f, 0f, 0f, 5.55f, 5.55f, 1.25f, rojoNeon, true);
            m.AgregarCaja(0f, 0f, 0f, 11.3f, 2.2f, 0.75f, titanioOscuro, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCaja(0f, 0f, 0f, 2.2f, 11.3f, 0.75f, titanioOscuro, false, TipoMaterial3D.MetalTitanio);

            m.AgregarOctaedro(4.9f, 0f, 2.2f, 0.9f, 1.6f, 1.6f, rojoNeon, true);
            m.AgregarOctaedro(-4.9f, 0f, 2.2f, 0.9f, 1.6f, 1.6f, rojoNeon, true);
            m.AgregarOctaedro(0f, 4.9f, -2.2f, 1.6f, 0.9f, 1.6f, rojoNeon, true);
            m.AgregarOctaedro(0f, -4.9f, -2.2f, 1.6f, 0.9f, 1.6f, rojoNeon, true);

            m.AgregarOctaedro(0f, 0f, 5.2f, 2.0f, 2.0f, 1.1f, nucleoCarmesi, true);
            m.AgregarOctaedro(0f, 0f, -5.2f, 2.0f, 2.0f, 1.1f, nucleoCarmesi, true);

            return m;
        }

        public static ModeloObj3D CrearGuadanaSegadora()
        {
            var m = new ModeloObj3D();

            Color negroCarbono = Color.FromArgb(24, 28, 36);
            Color titanioOscuro = Color.FromArgb(56, 64, 78);
            Color aceroReforzado = Color.FromArgb(82, 92, 110);
            Color rojoNeon = Color.FromArgb(255, 24, 52);
            Color filoIncandescente = Color.FromArgb(255, 115, 130);

            // 1. Pomo trasero y empuñadura cilíndrica
            m.AgregarPlacaBiselada(-9.5f, 0f, 0f, 2.8f, 2.4f, 2.4f, 0f, 0f, 0f, aceroReforzado, titanioOscuro, TipoMaterial3D.MetalTitanio);
            m.AgregarCaja(-9.2f, 0f, 1.3f, 1.2f, 1.2f, 0.5f, rojoNeon, true);
            m.AgregarCilindroRotado(-4.0f, 0f, 0f, 0.95f, 0.95f, 0.95f, 0.95f, 8.2f, 10, 0f, 90f, 0f, negroCarbono, false, TipoMaterial3D.BlindajeCarbono);

            // 2. Astil cilíndrico segmentado de titanio + conductos rojo neón
            m.AgregarCilindroRotado(10.0f, 0f, 0f, 1.05f, 1.05f, 1.05f, 1.05f, 20.0f, 10, 0f, 90f, 0f, titanioOscuro, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCilindroRotado(5.0f, 0f, 0f, 1.35f, 1.35f, 1.35f, 1.35f, 2.2f, 10, 0f, 90f, 0f, negroCarbono, false, TipoMaterial3D.BlindajeCarbono);
            m.AgregarCilindroRotado(13.0f, 0f, 0f, 1.35f, 1.35f, 1.35f, 1.35f, 2.2f, 10, 0f, 90f, 0f, negroCarbono, false, TipoMaterial3D.BlindajeCarbono);

            m.AgregarCaja(10.0f, -1.15f, 0.4f, 19.0f, 0.5f, 0.6f, rojoNeon, true);
            m.AgregarCaja(10.0f, 1.15f, 0.4f, 19.0f, 0.5f, 0.6f, rojoNeon, true);

            // 3. Cabezal mecánico generador de plasma
            m.AgregarPlacaBiselada(21.8f, -1.2f, 0f, 5.2f, 4.4f, 3.2f, 0f, 0f, 0f, negroCarbono, aceroReforzado, TipoMaterial3D.MetalTitanio);
            m.AgregarCilindroRotado(22.2f, -1.4f, 0f, 1.5f, 1.5f, 1.5f, 1.5f, 3.4f, 10, 90f, 0f, 0f, rojoNeon, true);

            // 4. Hoja medialuna curva de plasma con costillas internas (idéntica al render conceptual)
            m.AgregarCajaRotada(22.5f, -6.5f, 0f, 3.4f, 7.5f, 1.1f, 0f, 0f, 18f, titanioOscuro, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCajaRotada(23.6f, -6.8f, 0f, 1.8f, 7.6f, 0.7f, 0f, 0f, 18f, filoIncandescente, true);

            m.AgregarCajaRotada(19.2f, -12.8f, 0f, 3.0f, 7.8f, 1.0f, 0f, 0f, 46f, negroCarbono, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCajaRotada(20.2f, -13.6f, 0f, 1.7f, 8.0f, 0.65f, 0f, 0f, 46f, rojoNeon, true);

            m.AgregarCajaRotada(13.2f, -17.4f, 0f, 2.3f, 7.5f, 0.9f, 0f, 0f, 74f, titanioOscuro, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCajaRotada(13.6f, -18.3f, 0f, 1.6f, 7.8f, 0.6f, 0f, 0f, 74f, filoIncandescente, true);

            // Costillas estructurales internas de la hoja de energía
            m.AgregarCajaRotada(21.2f, -8.5f, 0f, 2.8f, 0.9f, 0.8f, 0f, 0f, -20f, aceroReforzado, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCajaRotada(17.5f, -13.5f, 0f, 2.8f, 0.9f, 0.8f, 0f, 0f, 15f, aceroReforzado, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCajaRotada(12.2f, -16.8f, 0f, 2.4f, 0.8f, 0.7f, 0f, 0f, 45f, aceroReforzado, false, TipoMaterial3D.MetalTitanio);

            // Punta afilada
            m.AgregarCajaRotada(7.2f, -18.8f, 0f, 1.4f, 6.2f, 0.65f, 0f, 0f, 96f, rojoNeon, true);
            m.AgregarCajaRotada(4.2f, -18.4f, 0f, 0.8f, 3.6f, 0.45f, 0f, 0f, 108f, filoIncandescente, true);

            return m;
        }
    }
}