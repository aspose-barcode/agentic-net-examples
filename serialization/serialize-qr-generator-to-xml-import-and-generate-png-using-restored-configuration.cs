// Title: Serialize QR Code Generator Configuration to XML and Regenerate PNG
// Description: Demonstrates how to export a QR code generator's settings to an XML file, then import the configuration and generate a PNG image using the restored settings.
// Category-Description: This example belongs to the Aspose.BarCode generation and serialization category. It showcases the BarcodeGenerator class for creating QR codes, the ExportToXml method for persisting configuration, and the ImportFromXml method for restoring settings. Typical use cases include saving barcode generation parameters for later reuse, sharing configurations across services, or version‑controlling barcode designs. Developers working with barcode creation often need to serialize settings to XML or JSON to ensure consistent output across environments.
// Prompt: Serialize QR generator to XML, import, and generate PNG using the restored configuration.
// Tags: qr, barcode, serialization, xml, png, generation, aspose.barcode, configuration

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that serializes a QR code generator's configuration to XML,
/// then restores the configuration and generates a PNG image using the restored settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a temporary working directory,
    /// generates a QR code, exports its configuration to XML, imports the configuration,
    /// and saves both the original and restored images to PNG files.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary directory for the demo files
        string tempDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempDir);

        // Define file paths for the XML configuration and PNG images
        string xmlPath = Path.Combine(tempDir, "qrConfig.xml");
        string pngPathOriginal = Path.Combine(tempDir, "qrOriginal.png");
        string pngPathRestored = Path.Combine(tempDir, "qrRestored.png");

        // -----------------------------------------------------------------
        // 1. Generate a QR code, configure its appearance, save the image,
        //    and export the generator's configuration to an XML file.
        // -----------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World"))
        {
            // Set the module size (X dimension) to 4 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the original QR code as a PNG image
            generator.Save(pngPathOriginal, BarCodeImageFormat.Png);

            // Export the current generator configuration to XML
            generator.ExportToXml(xmlPath);
        }

        // -----------------------------------------------------------------
        // 2. Import the previously saved XML configuration and generate a new PNG
        //    using the restored settings.
        // -----------------------------------------------------------------
        using (var importedGen = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            // Save the restored QR code as a PNG image
            importedGen.Save(pngPathRestored, BarCodeImageFormat.Png);
        }

        // Output the locations of the generated files for verification
        Console.WriteLine($"Original PNG: {pngPathOriginal}");
        Console.WriteLine($"Restored PNG: {pngPathRestored}");
        Console.WriteLine($"XML config: {xmlPath}");
    }
}