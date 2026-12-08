// Title: Generate Code128 barcode without human‑readable text
// Description: Creates a Code128 barcode image, disables the display of the code text, and saves it as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce barcode images. Typical use cases include creating barcodes for product labeling, inventory tracking, and document automation where visual code text may be omitted for a cleaner appearance. Developers often need to control barcode appearance, format, and output location, making this pattern a common reference in barcode‑related projects.
// Prompt: Generate a barcode, set ShowCodeText to false, and confirm only bars are present in the output file.
// Tags: code128, barcode generation, hide code text, png, aspose.barcode, image output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Code128 barcode image without displaying the human‑readable code text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, saves it, and reports the result.
    /// </summary>
    static void Main()
    {
        // Define a unique temporary directory for the output file
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG image
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Initialize the barcode generator with Code128 symbology and the desired value
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
        {
            // Hide the human‑readable code text (no text displayed under the bars)
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the barcode image in PNG format to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Verify that the file was created and inform the user
        if (File.Exists(outputPath))
        {
            Console.WriteLine("Barcode generated without code text at: " + outputPath);
        }
        else
        {
            Console.WriteLine("Failed to generate barcode.");
        }
    }
}