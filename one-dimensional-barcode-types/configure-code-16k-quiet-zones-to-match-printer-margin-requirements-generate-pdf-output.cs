// Title: Configure Code 16K Quiet Zones and Export to PDF (fallback to PNG)
// Description: Demonstrates how to set quiet zone coefficients for a Code 16K barcode, then save it as a PDF, with a fallback to PNG when a license is required.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode parameters such as quiet zones and module size, and how to export the generated barcode to PDF. It uses the BarcodeGenerator class together with EncodeTypes and BarCodeImageFormat. Typical scenarios include preparing barcodes for print layouts where printer margins must be respected, and handling licensing constraints by providing alternative image formats.
// Prompt: Configure Code 16K quiet zones to match printer margin requirements, generate PDF output.
// Tags: code16k, quietzone, pdf, png, barcode, generation, aspose.barcode, aspose.drawing

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a Code 16K barcode, configures its quiet zones to align with printer margins,
/// and attempts to save the result as a PDF. If a licensed version is not available,
/// the barcode is saved as a PNG instead.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Sets up barcode parameters, handles PDF export,
    /// and provides a fallback to PNG when necessary.
    /// </summary>
    static void Main()
    {
        // Output file names
        string outputPdf = "Code16K.pdf";
        string outputPng = "Code16K.png";

        // Create a barcode generator for Code 16K with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.Code16K, "Aspose.Barcode"))
        {
            // Set the module (X) dimension in pixels; this controls barcode size
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure quiet zones (left and right) to match printer margin requirements
            generator.Parameters.Barcode.Code16K.QuietZoneLeftCoef = 10;
            generator.Parameters.Barcode.Code16K.QuietZoneRightCoef = 10;

            try
            {
                // Attempt to save the barcode as a PDF document
                generator.Save(outputPdf, BarCodeImageFormat.Pdf);
                Console.WriteLine($"Barcode saved as PDF: {outputPdf}");
            }
            catch (BarCodeException ex) when (ex.Message.Contains("evaluation"))
            {
                // PDF export for Code 16K requires a licensed version; fall back to PNG
                Console.WriteLine("PDF export for Code16K requires a licensed version. Saving as PNG instead.");
                generator.Save(outputPng, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved as PNG: {outputPng}");
            }
        }
    }
}