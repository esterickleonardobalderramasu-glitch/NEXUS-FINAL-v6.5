#nullable enable
using System.Drawing;

namespace NexusVideojuegoEngine.Models3D
{
    public static class JugadorModel3D
    {
        public static ModeloObj3D CrearCyberNinjaSigilo()
        {
            var m = new ModeloObj3D();

            Color negroCarbono = Color.FromArgb(30, 34, 44);
            Color grisSigilo = Color.FromArgb(52, 58, 72);
            Color titanioAcero = Color.FromArgb(78, 86, 104);
            Color rojoNeon = Color.FromArgb(255, 24, 52);
            Color nucleoCarmesi = Color.FromArgb(255, 115, 135);

            // 1. Botas tácticas esculpidas + propulsores de talón
            m.AgregarPlacaBiselada(0.8f, -5.0f, 2.4f, 8.2f, 4.6f, 4.6f, 0f, 0f, 0f, negroCarbono, grisSigilo);
            m.AgregarPlacaBiselada(0.8f, 5.0f, 2.4f, 8.2f, 4.6f, 4.6f, 0f, 0f, 0f, negroCarbono, grisSigilo);
            m.AgregarCaja(-3.2f, -5.0f, 2.2f, 1.3f, 3.6f, 1.3f, rojoNeon, true);
            m.AgregarCaja(-3.2f, 5.0f, 2.2f, 1.3f, 3.6f, 1.3f, rojoNeon, true);

            // 2. Piernas anatómicas (pantorrilla y muslo cónicos) + rodilleras blindadas
            m.AgregarCilindroRotado(0f, -5.0f, 9.0f, 2.3f, 2.1f, 2.8f, 2.5f, 9.5f, 10, 0f, 0f, 0f, grisSigilo, false, TipoMaterial3D.BlindajeCarbono);
            m.AgregarCilindroRotado(0f, 5.0f, 9.0f, 2.3f, 2.1f, 2.8f, 2.5f, 9.5f, 10, 0f, 0f, 0f, grisSigilo, false, TipoMaterial3D.BlindajeCarbono);
            m.AgregarCilindroRotado(0f, -5.0f, 17.5f, 2.8f, 2.5f, 3.4f, 3.1f, 8.5f, 10, 0f, 0f, 0f, negroCarbono, false, TipoMaterial3D.BlindajeCarbono);
            m.AgregarCilindroRotado(0f, 5.0f, 17.5f, 2.8f, 2.5f, 3.4f, 3.1f, 8.5f, 10, 0f, 0f, 0f, negroCarbono, false, TipoMaterial3D.BlindajeCarbono);

            // Rodilleras y nodos circulares rojo neón en caderas
            m.AgregarOctaedro(3.0f, -5.0f, 13.8f, 1.4f, 2.2f, 2.4f, titanioAcero, false, TipoMaterial3D.MetalTitanio);
            m.AgregarOctaedro(3.0f, 5.0f, 13.8f, 1.4f, 2.2f, 2.4f, titanioAcero, false, TipoMaterial3D.MetalTitanio);
            m.AgregarEsferaLowPoly(0f, -8.0f, 20.5f, 1.5f, 1.1f, 1.5f, rojoNeon, true);
            m.AgregarEsferaLowPoly(0f, 8.0f, 20.5f, 1.5f, 1.1f, 1.5f, rojoNeon, true);

            // 3. Cintura atlética y torso blindado Cyber-Recon con placas biseladas
            m.AgregarCilindroRotado(0f, 0f, 23.2f, 4.8f, 7.2f, 5.4f, 8.0f, 4.8f, 12, 0f, 0f, 0f, titanioAcero, false, TipoMaterial3D.MetalTitanio);
            m.AgregarPlacaBiselada(0.4f, 0f, 32.5f, 11.2f, 16.4f, 15.2f, 0f, 0f, 0f, negroCarbono, grisSigilo);

            // Placas pectorales y dorsales esculpidas
            m.AgregarPlacaBiselada(5.5f, -3.8f, 34.5f, 2.8f, 6.2f, 8.2f, 0f, -8f, 10f, grisSigilo, titanioAcero);
            m.AgregarPlacaBiselada(5.5f, 3.8f, 34.5f, 2.8f, 6.2f, 8.2f, 0f, -8f, -10f, grisSigilo, titanioAcero);
            m.AgregarOctaedro(6.8f, 0f, 35.0f, 1.2f, 2.0f, 2.4f, nucleoCarmesi, true);

            // 4. Hombreras curvas de sigilo con filo rojo neón
            m.AgregarEsferaLowPoly(0f, -10.6f, 38.2f, 4.6f, 3.2f, 3.6f, grisSigilo, false, TipoMaterial3D.BlindajeCarbono);
            m.AgregarEsferaLowPoly(0f, 10.6f, 38.2f, 4.6f, 3.2f, 3.6f, grisSigilo, false, TipoMaterial3D.BlindajeCarbono);
            m.AgregarCaja(-1.5f, -12.9f, 38.5f, 4.5f, 0.9f, 1.1f, rojoNeon, true);
            m.AgregarCaja(-1.5f, 12.9f, 38.5f, 4.5f, 0.9f, 1.1f, rojoNeon, true);

            // 5. Mochila Jetpack Compacta + Propulsores Cilíndricos + 4 Aletas + Columna RIG
            m.AgregarPlacaBiselada(-6.6f, 0f, 33.0f, 4.6f, 10.2f, 13.0f, 0f, 0f, 0f, grisSigilo, titanioAcero);

            // Toberas cilíndricas gemelas con plasma rojo neón
            m.AgregarCilindroRotado(-8.3f, -3.6f, 27.2f, 1.7f, 1.7f, 2.1f, 2.1f, 4.8f, 10, 0f, 0f, 0f, titanioAcero, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCilindroRotado(-8.3f, 3.6f, 27.2f, 1.7f, 1.7f, 2.1f, 2.1f, 4.8f, 10, 0f, 0f, 0f, titanioAcero, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCilindroRotado(-8.3f, -3.6f, 24.6f, 1.3f, 1.3f, 1.3f, 1.3f, 1.0f, 10, 0f, 0f, 0f, nucleoCarmesi, true);
            m.AgregarCilindroRotado(-8.3f, 3.6f, 24.6f, 1.3f, 1.3f, 1.3f, 1.3f, 1.0f, 10, 0f, 0f, 0f, nucleoCarmesi, true);

            // 4 Aletas aerodinámicas inclinadas
            m.AgregarCajaRotada(-9.5f, -7.2f, 38.5f, 7.6f, 1.2f, 2.5f, 0f, -28f, -22f, titanioAcero, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCajaRotada(-9.5f, 7.2f, 38.5f, 7.6f, 1.2f, 2.5f, 0f, -28f, 22f, titanioAcero, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCajaRotada(-9.0f, -6.8f, 31.0f, 6.6f, 1.2f, 2.3f, 0f, 24f, -20f, titanioAcero, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCajaRotada(-9.0f, 6.8f, 31.0f, 6.6f, 1.2f, 2.3f, 0f, 24f, 20f, titanioAcero, false, TipoMaterial3D.MetalTitanio);

            // Columna RIG segmentada rojo neón en la espalda
            for (int i = 0; i < 4; i++)
            {
                m.AgregarCaja(-9.3f, 0f, 29.0f + i * 2.8f, 1.4f, 2.3f, 1.7f, i == 3 ? nucleoCarmesi : rojoNeon, true);
            }

            // 6. Brazos cilíndricos articulados
            m.AgregarCilindroRotado(4.2f, -10.5f, 30.2f, 1.9f, 1.9f, 2.2f, 2.2f, 10.5f, 10, 0f, 82f, 0f, grisSigilo, false, TipoMaterial3D.BlindajeCarbono);
            m.AgregarCilindroRotado(4.8f, 10.2f, 30.2f, 1.9f, 1.9f, 2.2f, 2.2f, 10.5f, 10, 0f, 82f, 0f, grisSigilo, false, TipoMaterial3D.BlindajeCarbono);

            // 7. Casco Cyber-Ninja redondeado + Antenas laterales + Visor afilado en V Rojo Neón
            m.AgregarEsferaLowPoly(0.8f, 0f, 46.6f, 5.8f, 5.2f, 5.6f, negroCarbono, false, TipoMaterial3D.BlindajeCarbono);
            m.AgregarPlacaBiselada(-0.4f, 0f, 46.8f, 8.6f, 8.8f, 8.6f, 0f, 0f, 0f, negroCarbono, grisSigilo);

            // Antenas/aletas laterales del casco
            m.AgregarCajaRotada(-0.5f, -5.2f, 49.6f, 2.2f, 1.0f, 5.2f, 0f, -18f, 0f, titanioAcero, false, TipoMaterial3D.MetalTitanio);
            m.AgregarCajaRotada(-0.5f, 5.2f, 49.6f, 2.2f, 1.0f, 5.2f, 0f, -18f, 0f, titanioAcero, false, TipoMaterial3D.MetalTitanio);

            // Visor afilado en V rojo neón con núcleo brillante
            m.AgregarCajaRotada(6.0f, -2.2f, 46.8f, 1.5f, 4.4f, 1.7f, 18f, 0f, -14f, rojoNeon, true);
            m.AgregarCajaRotada(6.0f, 2.2f, 46.8f, 1.5f, 4.4f, 1.7f, -18f, 0f, 14f, rojoNeon, true);
            m.AgregarPiramide(6.3f, 0f, 46.4f, 44.6f, 1.3f, 2.1f, nucleoCarmesi, true);

            return m;
        }
    }
}