// Title: Generate QR Code from XML and Save as PNG
// Description: Demonstrates importing a QR code definition from an XML file created by Aspose.BarCode and saving the resulting barcode as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation and import/export category. It showcases the BarcodeGenerator class for creating QR codes, exporting its configuration to XML, and later importing that XML to regenerate the barcode. Developers often need to persist barcode settings, share them across services, or batch‑process barcodes, making import/export a common workflow.
// Prompt: Import a QR generator XML file and produce a PNG barcode image.
// Tags: qr, barcode, generation, import, export, png, aspose.barcode, xml

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a QR code XML definition if it does not exist,
/// imports the definition, and saves the barcode as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a temporary working directory for the example files.
        string tempDir = Path.Combine(Path.GetTempPath(), "QrGenExample");
        Directory.CreateDirectory(tempDir);

        // Paths for the XML definition and the resulting PNG image.
        string xmlPath = Path.Combine(tempDir, "qr_generator.xml");
        string pngPath = Path.Combine(tempDir, "qr_barcode.png");

        // If the XML file does not exist, generate a QR code and export its settings to XML.
        if (!File.Exists(xmlPath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Text"))
            {
                // Set the module size (X dimension) for the QR code.
                generator.Parameters.Barcode.XDimension.Pixels = 4f;
                // Export the generator configuration to an XML file.
                generator.ExportToXml(xmlPath);
            }
        }

        // Verify that the XML file was created successfully.
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine($"XML file not found: {xmlPath}");
            return;
        }

        // Import the barcode generator settings from the XML file.
        using (var generator = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            // Save the generated QR code as a PNG image.
            generator.Save(pngPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG image was saved.
        Console.WriteLine($"QR barcode image saved to: {pngPath}");
    }
}