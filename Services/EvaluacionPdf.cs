using System.Globalization;
using Evaluaciones.Models;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Drawing;
using PdfSharp.Fonts;

namespace Evaluaciones.Services;

/// Genera en el servidor el PDF del formato FR-RH-001 (PDFsharp + MigraDoc, licencia MIT).
public static class EvaluacionPdf
{
    static readonly CultureInfo Mx = new("es-MX");
    static readonly Color Azul = Color.FromRgb(0x09, 0x60, 0xB6);
    static bool _ini;
    static readonly string Esp = new(' ', 4);

    static string F(DateTime? d) => d?.ToString("dd/MM/yyyy") ?? "";
    static string M(decimal? m) => m?.ToString("C2", Mx) ?? "";
    static string Marca(bool b) => b ? "[X]" : "[   ]";

    public static string NombreArchivo(Evaluacion e)
    {
        var limpio = string.Concat((string.IsNullOrWhiteSpace(e.Colaborador) ? "SinNombre" : e.Colaborador.Trim())
            .Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c)).Replace(' ', '_');
        return $"Evaluacion_{limpio}_{e.FechaEvaluacion:yyyy-MM-dd}.pdf";
    }

    public static byte[] Generar(Evaluacion e, string rutaMembrete)
    {
        if (!_ini) { GlobalFontSettings.UseWindowsFontsUnderWindows = true; _ini = true; }

        // Si está terminada se usa el resultado congelado; si no, el calculado.
        var total = e.Terminada && e.TotalFinal is decimal t ? t : e.PuntuacionTotal;
        var clasif = e.Terminada && e.ClasificacionFinal is string c ? c : e.Clasificacion;
        var desde = e.Terminada ? e.PeriodoDesdeFinal : e.PeriodoDesde;
        var hasta = e.Terminada ? e.PeriodoHastaFinal : e.PeriodoHasta;
        var nuevo = e.Terminada ? e.NuevoSueldoFinal : e.NuevoSueldo;

        var doc = new Document();
        doc.Info.Title = "Evaluación anual de desempeño";
        var n = doc.Styles[StyleNames.Normal]!;
        n.Font.Name = "Arial"; n.Font.Size = 10;
        n.ParagraphFormat.SpaceAfter = 3; n.ParagraphFormat.SpaceBefore = 0;

        var s = doc.AddSection();
        var ps = s.PageSetup;
        ps.PageWidth = Unit.FromInch(8.5); ps.PageHeight = Unit.FromInch(11);
        ps.TopMargin = Unit.FromInch(2.1); ps.BottomMargin = Unit.FromInch(1.4);
        ps.LeftMargin = Unit.FromInch(0.75); ps.RightMargin = Unit.FromInch(0.75);

        // ---- Página 1
        var h = s.AddParagraph("FORMATO DE EVALUACIÓN ANUAL DE DESEMPEÑO");
        h.Format.Font.Bold = true; h.Format.Font.Size = 12; h.Format.Alignment = ParagraphAlignment.Center; h.Format.SpaceAfter = 4;

        Sec(s, "01  DATOS GENERALES");
        Tabla(s, new[] { 1.75, 1.75, 1.75, 1.75 }, new[] { "Campo", "Información", "Campo", "Información" }, new[]
        {
            new[] { "Colaborador", e.Colaborador, "Puesto", e.Puesto },
            new[] { "Departamento", e.Departamento, "Jefe inmediato", e.JefeInmediato },
            new[] { "Fecha de ingreso", F(e.FechaIngreso), "Aniversario laboral", F(e.Aniversario) },
            new[] { "Periodo evaluado", desde is null ? "" : $"{F(desde)} al {F(hasta)}", "Fecha de evaluación", F(e.FechaEvaluacion) },
        });

        Sec(s, "02  INSTRUCCIONES Y ESCALA DE CALIFICACIÓN");
        s.AddParagraph("El jefe inmediato deberá evaluar el periodo completo con evidencia objetiva. Asigne una calificación del 1 al 5 a cada factor. La puntuación ponderada se calcula como: (calificación ÷ 5) × peso del factor.");
        Tabla(s, new[] { 1.4, 1.4, 1.4, 1.4, 1.4 }, new[] { "1 · Deficiente", "2 · Bajo", "3 · Satisfactorio", "4 · Muy bueno", "5 · Sobresaliente" }, new[]
        {
            new[] { "No cumple", "Cumple parcialmente", "Cumple lo esperado", "Supera lo esperado", "Supera consistentemente" },
        }, centro: new[] { true, true, true, true, true });

        Sec(s, "03  EVALUACIÓN DE DESEMPEÑO");
        var calificada = e.Factores.Any(f => f.Calif.HasValue);
        var filas = e.Factores.Select(f => new[]
        {
            f.Nombre, f.Peso.ToString("0.##") + "%", f.Indicadores, f.Calif?.ToString() ?? "", f.Calif.HasValue ? f.Puntos.ToString("0.00") : "",
        }).ToList();
        filas.Add(new[] { "RESULTADO TOTAL", e.PesoTotal.ToString("0.##") + "%", "", "", calificada ? total.ToString("0.00") : "" });
        Tabla(s, new[] { 1.96, 0.98, 2.38, 0.84, 0.84 }, new[] { "Factor", "Porcentaje", "Indicadores a considerar", "Calif. 1–5", "Puntos" }, filas,
            centro: new[] { false, true, false, true, true }, negritaUltima: true);

        // ---- Página 2
        s.AddPageBreak();
        s.AddParagraph("Evidencias por factor (indicadores, proyectos, reportes, incidencias, resultados):");
        Area(s, e.Evidencias);

        Sec(s, "04  RESULTADO Y CLASIFICACIÓN");
        Tabla(s, new[] { 1.75, 1.75, 1.75, 1.75 }, new[] { "Puntuación", "Clasificación", "Puntuación", "Clasificación" }, new[]
        {
            new[] { "90–100", "Sobresaliente", "80–89", "Muy bueno" },
            new[] { "70–79", "Satisfactorio", "60–69", "Requiere mejora" },
            new[] { "Menos de 60", "Insatisfactorio", "", "" },
        });
        var po = s.AddParagraph("Puntuación obtenida: ");
        po.AddFormattedText(calificada ? total.ToString("0.00") : "____", TextFormat.Bold);
        po.AddText(" / 100" + new string(' ', 8) + "Clasificación: ");
        po.AddFormattedText(calificada ? clasif : "__________", TextFormat.Bold);

        Sec(s, "05  BALANCE DEL PERIODO");
        s.AddParagraph("Principales logros y contribuciones:"); Area(s, e.Logros);
        s.AddParagraph("Áreas de oportunidad y dificultades identificadas:"); Area(s, e.AreasOportunidad);
        s.AddParagraph("Capacitación, nuevas responsabilidades o crecimiento profesional:"); Area(s, e.Capacitacion);

        Sec(s, "06  OBJETIVOS PARA EL SIGUIENTE PERIODO");
        Tabla(s, new[] { 3.2, 2.4, 1.4 }, new[] { "Objetivo / compromiso medible", "Indicador / meta", "Fecha objetivo" },
            e.Objetivos.Select(o => new[] { o.Descripcion, o.Meta, F(o.Fecha) }).ToList(), centro: new[] { false, false, true });

        // ---- Página 3
        s.AddPageBreak();
        Sec(s, "07  REVISIÓN SALARIAL (USO EXCLUSIVO DE RH Y DIRECCIÓN)");
        s.AddParagraph("La evaluación de desempeño es un insumo para la revisión salarial; el resultado no constituye autorización ni derecho automático a incremento.");
        Tabla(s, new[] { 1.75, 1.75, 1.75, 1.75 }, new[] { "Concepto", "Dato", "Concepto", "Dato" }, new[]
        {
            new[] { "Sueldo mensual actual", M(e.SueldoActual), "Último ajuste salarial", F(e.UltimoAjuste) },
            new[] { "Tabulador / banda del puesto", e.Tabulador, "Equidad interna revisada", SiNo(e.EquidadRevisada) },
            new[] { "Incremento propuesto", e.IncrementoPct is decimal p ? p.ToString("0.##") + " %" : "", "Monto propuesto", M(e.MontoPropuesto) },
            new[] { "Nuevo sueldo propuesto", M(nuevo), "Disponibilidad presupuestal", SiNo(e.DisponibilidadPresupuestal) },
        });
        var rec = s.AddParagraph("Recomendación: ");
        Opcion(rec, e.Recomendacion == "Incremento", "Proponer incremento por mérito" + Esp);
        Opcion(rec, e.Recomendacion == "Sin incremento", "Sin incremento por mérito" + Esp);
        Opcion(rec, e.Recomendacion == "Revaluar", $"Revaluar en {(e.MesesRevaluar?.ToString() ?? "______")} meses");
        s.AddParagraph("Justificación del dictamen:"); Area(s, e.Justificacion);

        // ---- Página 4
        s.AddPageBreak();
        Sec(s, "08  AUTORIZACIONES Y COMUNICACIÓN");
        Tabla(s, new[] { 1.75, 1.75, 1.75, 1.75 }, new[] { "Participante", "Nombre", "Firma", "Fecha" },
            e.Firmas.Select(f => new[] { f.Rol, f.Nombre, "", F(f.Fecha) }).ToList(), centro: new[] { false, false, false, true }, altoMin: 0.38);
        var res = s.AddParagraph("Resolución: ");
        Opcion(res, e.Resolucion == "Aprobado", "Aprobado" + Esp);
        Opcion(res, e.Resolucion == "Modificado", "Modificado" + Esp);
        Opcion(res, e.Resolucion == "No aprobado", "No aprobado" + Esp + "|" + Esp);
        res.AddText($"Incremento autorizado: {(e.IncrementoAutorizado is decimal a ? a.ToString("0.##") : "______")} %");
        s.AddParagraph("Fecha efectiva del ajuste, si procede: " + (e.FechaEfectiva is null ? "____ / ____ / ____" : F(e.FechaEfectiva)));
        s.AddParagraph("Fecha de retroalimentación al colaborador: " + (e.FechaRetroalimentacion is null ? "____ / ____ / ____" : F(e.FechaRetroalimentacion)));
        s.AddParagraph("Acuse del colaborador (conocimiento del resultado, no necesariamente conformidad):");
        s.AddParagraph("Nombre y firma: " + (string.IsNullOrWhiteSpace(e.AcuseNombre) ? "______________________________________________" : e.AcuseNombre)
            + Esp + "Fecha: " + (e.AcuseFecha is null ? "___________________" : F(e.AcuseFecha)));
        Sec(s, "09  OBSERVACIONES FINALES");
        Area(s, e.Observaciones);
        var nota = s.AddParagraph("Nota de control: RH resguardará el documento de manera confidencial. Los ajustes obligatorios por ley, contrato o condiciones previamente reconocidas se gestionan de forma independiente.");
        nota.Format.Font.Size = 8; nota.Format.SpaceBefore = 8;

        // ---- Anexos de evidencia
        if (e.Archivos.Count > 0)
        {
            s.AddPageBreak();
            Sec(s, "ANEXOS DE EVIDENCIA");
            foreach (var ar in e.Archivos)
            {
                s.AddParagraph(ar.Nombre).Format.SpaceBefore = 6;
                if (ar.Tipo is "image/png" or "image/jpeg" or "image/jpg")
                {
                    try
                    {
                        using var xi = XImage.FromStream(new MemoryStream(ar.Datos));
                        double w = 6.9, hgt = w * xi.PixelHeight / xi.PixelWidth;
                        if (hgt > 3.2) { hgt = 3.2; w = hgt * xi.PixelWidth / xi.PixelHeight; }
                        var img = s.AddImage("base64:" + Convert.ToBase64String(ar.Datos));
                        img.Width = Unit.FromInch(w); img.Height = Unit.FromInch(hgt);
                    }
                    catch { /* si no se puede incrustar, queda solo el nombre */ }
                }
            }
        }

        var r = new PdfDocumentRenderer { Document = doc };
        r.RenderDocument();
        var pdf = r.PdfDocument;

        using (var membrete = XImage.FromFile(rutaMembrete))
        {
            for (int i = 0; i < pdf.PageCount; i++)
            {
                var pg = pdf.Pages[i];
                using var g = XGraphics.FromPdfPage(pg, XGraphicsPdfPageOptions.Prepend);
                g.DrawImage(membrete, 0, 0, pg.Width.Point, pg.Height.Point);
            }
        }
        using (var g = XGraphics.FromPdfPage(pdf.Pages[0], XGraphicsPdfPageOptions.Append))
        {
            var f = new XFont("Arial", 9, XFontStyleEx.Regular);
            var gris = new XSolidBrush(XColor.FromArgb(0xBF, 0xBF, 0xBF));
            var lineas = new[] { "Código: FR-RH-001", "Versión: 01", "Uso confidencial", "Periodicidad: aniversario laboral" };
            for (int i = 0; i < lineas.Length; i++)
                g.DrawString(lineas[i], f, gris, new XRect(0, 0.62 * 72 + i * 12, pdf.Pages[0].Width.Point - 0.75 * 72, 12), new XStringFormat { Alignment = XStringAlignment.Far, LineAlignment = XLineAlignment.Near });
        }

        using var ms = new MemoryStream();
        pdf.Save(ms, false);
        return ms.ToArray();
    }

    static string SiNo(bool? v) => $"{Marca(v == true)} Sí{Esp}{Marca(v == false)} No";

    static void Opcion(Paragraph p, bool marcada, string texto)
    {
        p.AddFormattedText(Marca(marcada) + " ", marcada ? TextFormat.Bold : TextFormat.NotBold);
        p.AddText(texto);
    }

    static void Sec(Section s, string texto)
    {
        var p = s.AddParagraph(texto);
        p.Format.Font.Bold = true; p.Format.SpaceBefore = 8; p.Format.SpaceAfter = 3; p.Format.KeepWithNext = true;
    }

    static void Area(Section s, string texto)
    {
        var p = s.AddParagraph();
        var lineas = (texto ?? "").Replace("\r", "").Split('\n');
        for (int i = 0; i < Math.Max(lineas.Length, 2); i++)
        {
            if (i > 0) p.AddLineBreak();
            if (i < lineas.Length) p.AddText(lineas[i]);
        }
        p.Format.Borders.Bottom.Width = 0.5; p.Format.Borders.Bottom.Color = Colors.Black;
        p.Format.SpaceAfter = 6; p.Format.SpaceBefore = 2;
    }

    static void Tabla(Section s, double[] anchos, string[] enc, IEnumerable<string[]> filas, bool[]? centro = null, bool negritaUltima = false, double altoMin = 0.24)
    {
        var t = s.AddTable();
        t.Borders.Width = 0.5; t.Borders.Color = Colors.Black;
        t.TopPadding = 2; t.BottomPadding = 2; t.LeftPadding = 5; t.RightPadding = 5;
        foreach (var w in anchos) t.AddColumn(Unit.FromInch(w));

        var hr = t.AddRow();
        hr.HeadingFormat = true; hr.Shading.Color = Azul; hr.Format.Font.Color = Colors.White; hr.Format.Font.Bold = true;
        hr.Format.Alignment = ParagraphAlignment.Center; hr.VerticalAlignment = VerticalAlignment.Center; hr.Height = Unit.FromInch(0.24);
        for (int i = 0; i < enc.Length; i++) hr.Cells[i].AddParagraph(enc[i]);

        var lista = filas.ToList();
        for (int k = 0; k < lista.Count; k++)
        {
            var r = t.AddRow();
            r.Height = Unit.FromInch(altoMin); r.HeightRule = RowHeightRule.AtLeast; r.VerticalAlignment = VerticalAlignment.Center;
            r.KeepWith = 0;
            for (int i = 0; i < anchos.Length; i++)
            {
                var par = r.Cells[i].AddParagraph(lista[k][i] ?? "");
                par.Format.SpaceAfter = 0;
                if (centro?[i] == true) par.Format.Alignment = ParagraphAlignment.Center;
                if (negritaUltima && k == lista.Count - 1) par.Format.Font.Bold = true;
            }
        }
        s.AddParagraph().Format.SpaceAfter = 0;
    }
}
