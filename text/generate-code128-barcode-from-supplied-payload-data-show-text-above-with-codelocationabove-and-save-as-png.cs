// Title: Generate Code128 barcode with text above and save as PNG
// Description: Demonstrates creating a Code128 barcode from a payload, positioning the human‑readable text above the bars, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.Code128, configure CodeTextParameters (e.g., CodeLocation), and export to common image formats. Developers often need to embed barcodes in documents, labels, or UI components, and this pattern shows the typical steps for barcode creation, customization, and file output using Aspose.BarCode APIs.
// Prompt: Generate a Code128 barcode from supplied payload data, show text above with CodeLocation.Above, and save as PNG.
// Tags: code128, barcode, generation, png, aspose.barcode, codelocation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a Code128 barcode, places the human‑readable text above the bars,
/// and saves the image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the data to encode in the barcode.
        string payload = "Sample12345";

        // Build a temporary file path for the output PNG image.
        string outputPath = Path.Combine(Path.GetTempPath(), "code128.png");

        // Create a BarcodeGenerator for Code128 using the supplied payload.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, payload))
        {
            // Position the human‑readable text above the barcode bars.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Above;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}