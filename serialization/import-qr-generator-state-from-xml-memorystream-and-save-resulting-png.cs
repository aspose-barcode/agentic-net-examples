// Title: Import QR Generator State from XML and Save as PNG
// Description: Demonstrates exporting a QR barcode generator's configuration to an XML MemoryStream, importing it back, and saving the resulting barcode image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation and serialization category, showcasing how to use BarcodeGenerator to configure QR codes, export the generator state to XML, and later import it to recreate the barcode. Developers often need to persist barcode settings, share them across services, or recreate barcodes without redefining parameters, using classes like BarcodeGenerator, EncodeTypes, and BarCodeImageFormat.
// Prompt: Import QR generator state from an XML MemoryStream and save the resulting PNG.
// Tags: qr, barcode, import, export, xml, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that exports a QR barcode generator's configuration to XML,
/// imports it back, and saves the resulting barcode as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs the export/import workflow and writes the PNG file to a temporary directory.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare the output directory in the system's temporary folder.
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define the full path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "QrFromXml.png");

        // --------------------------------------------------------------------
        // Create and configure a QR barcode generator.
        // --------------------------------------------------------------------
        using (var originalGenerator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Text"))
        {
            // Set visual and error correction properties.
            originalGenerator.Parameters.Barcode.XDimension.Pixels = 4f;
            originalGenerator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;
            originalGenerator.Parameters.Barcode.QR.Version = QRVersion.Auto;

            // ----------------------------------------------------------------
            // Export the generator's state to an in‑memory XML stream.
            // ----------------------------------------------------------------
            using (var ms = new MemoryStream())
            {
                originalGenerator.ExportToXml(ms);
                ms.Position = 0; // Reset stream position for reading.

                // ----------------------------------------------------------------
                // Import the generator state from the XML stream to a new instance.
                // ----------------------------------------------------------------
                using (var importedGenerator = BarcodeGenerator.ImportFromXml(ms))
                {
                    // Save the imported generator's barcode as a PNG file.
                    importedGenerator.Save(outputPath, BarCodeImageFormat.Png);
                }
            }
        }

        // Inform the user where the image has been saved.
        Console.WriteLine($"QR barcode image saved to: {outputPath}");
    }
}