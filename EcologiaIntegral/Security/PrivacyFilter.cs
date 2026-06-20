using System;
using System.Text.RegularExpressions;

namespace EcologiaIntegral.Security
{
    public static class PrivacyFilter
    {
        // Palabras clave sensibles de carácter clínico/médico
        private static readonly string[] MedicalKeywords = new[]
        {
            "paciente", "clínico", "clinico", "médico", "medico", "historia clínica", "historia clinica",
            "diagnóstico", "diagnostico", "tratamiento", "enfermedad", "sinto", "receta", "medicamento",
            "psicología", "psicologia", "terapeuta", "enfermero", "enfermera", "consulta médica", 
            "consulta medica", "terapia", "expediente médico", "expediente medico", "registro clínico", 
            "registro clinico", "hospital", "clínica", "clinica"
        };

        // Palabras clave sensibles de carácter judicial o confidencial
        private static readonly string[] JudicialKeywords = new[]
        {
            "judicial", "juicio", "demanda", "expediente", "juzgado", "abogado", "tribunal", "fiscalía", 
            "fiscalia", "denuncia", "proceso legal"
        };

        /// <summary>
        /// Evalúa si un texto contiene información confidencial o sensible que viole el RNF3.
        /// Devuelve true si contiene datos sensibles y false si el texto es apto.
        /// </summary>
        public static bool ContainsSensitiveData(string text, out string reason)
        {
            reason = string.Empty;
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            string textLower = text.ToLowerInvariant();

            // 1. Validar palabras clave médicas
            foreach (var keyword in MedicalKeywords)
            {
                if (textLower.Contains(keyword))
                {
                    reason = $"Se detectó un término médico o clínico sensible: '{keyword}'. Por privacidad RNF3, no está permitido ingresar este tipo de datos.";
                    return true;
                }
            }

            // 2. Validar palabras clave judiciales
            foreach (var keyword in JudicialKeywords)
            {
                if (textLower.Contains(keyword))
                {
                    reason = $"Se detectó un término judicial o legal sensible: '{keyword}'. Por privacidad RNF3, no está permitido ingresar este tipo de datos.";
                    return true;
                }
            }

            // 3. Validar patrones de identificación personal de residentes o pacientes (ej. Cédula de identidad ecuatoriana de 10 dígitos)
            // Una cédula suele ser una cadena de 10 dígitos consecutivos
            if (Regex.IsMatch(text, @"\b\d{10}\b"))
            {
                reason = "Se detectó un posible número de Cédula de Identidad (10 dígitos). Por privacidad RNF3, no se permite almacenar identificaciones personales.";
                return true;
            }

            // 4. Validar expresiones que mencionen a un residente o paciente específico
            // Ej: "residente Juan", "paciente Carlos", etc.
            var residentPattern = @"\b(residente|paciente|sr|sra|srta|doctor|dra|abg|abogado|psicólogo|psicologo)\s+[A-ZÁÉÍÓÚÑ][a-záéíóúñ]+";
            if (Regex.IsMatch(text, residentPattern))
            {
                reason = "Se detectó la asociación de un nombre propio a un residente, paciente o profesional. Por privacidad RNF3, no está permitido ingresar nombres personales asociados a roles sensibles.";
                return true;
            }

            return false;
        }
    }
}
