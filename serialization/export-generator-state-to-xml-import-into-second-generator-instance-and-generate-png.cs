// Title: Export and Import Barcode Generator State via XML
// Description: Demonstrates exporting a BarcodeGenerator configuration to XML, importing it into a new instance, and generating PNG images.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to persist generator settings using ExportToXml and restore them with ImportFromXml. It highlights key API classes such as BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, which are commonly used for creating, configuring, and saving barcodes in various formats. Developers often need to reuse barcode configurations across sessions or share them between applications, making state export/import essential.
/// Prompt: Export generator state to XML, import into a second generator instance, and generate PNG.
/// Tags: barcode, qr, export, import, xml, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that exports a barcode generator's configuration to XML,
/// imports the configuration into a new generator instance, and creates PNG images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs the export, import, and image generation steps.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary output directory for all generated files.
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define file paths for the XML configuration and the PNG images.
        string xmlPath = Path.Combine(outputDir, "generator.xml");
        string originalPng = Path.Combine(outputDir, "original.png");
        string importedPng = Path.Combine(outputDir, "imported.png");

        // --------------------------------------------------------------------
        // Create the first barcode generator, configure it, export its state to XML,
        // and save the generated barcode as a PNG image.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
        {
            // Set the X-dimension (module size) of the QR code in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Persist the generator's configuration to an XML file.
            generator.ExportToXml(xmlPath);

            // Save the barcode image generated with the original configuration.
            generator.Save(originalPng, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Import the previously saved generator state from XML into a new instance
        // and generate a second PNG image using the imported configuration.
        // --------------------------------------------------------------------
        using (var importedGenerator = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            importedGenerator.Save(importedPng, BarCodeImageFormat.Png);
        }

        // Output the locations of the generated files for verification.
        Console.WriteLine("Exported XML: " + xmlPath);
        Console.WriteLine("Original PNG: " + originalPng);
        Console.WriteLine("Imported PNG: " + importedPng);
    }
}