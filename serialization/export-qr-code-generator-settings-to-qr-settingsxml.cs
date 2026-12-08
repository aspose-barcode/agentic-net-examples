// Title: Export QR Code Generator Settings to XML
// Description: Demonstrates how to export the configuration of a QR Code generator to an XML file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation and configuration category. It showcases the use of the BarcodeGenerator class together with QR-specific parameters (error correction level, version) and the ExportToXml method. Developers often need to persist barcode generator settings for reuse, auditing, or sharing across applications, making this pattern common in QR code generation workflows.
// Prompt: Export the QR Code generator settings to "qr_settings.xml".
// Tags: qr code, export, xml, settings, generator, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Provides an example that creates a QR Code generator, configures its parameters,
/// and exports those settings to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates QR Code settings and writes them to "qr_settings.xml".
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output XML file in the current working directory.
        string xmlPath = Path.Combine(Directory.GetCurrentDirectory(), "qr_settings.xml");

        // Initialize a QR Code generator with sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code"))
        {
            // Set the QR Code error correction level to high (Level H).
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelH;

            // Configure the QR Code version to be selected automatically.
            generator.Parameters.Barcode.QR.Version = QRVersion.Auto;

            // Define the foreground (bar) color of the QR Code.
            generator.Parameters.Barcode.BarColor = Color.Black;

            // Export the configured generator settings to the specified XML file.
            generator.ExportToXml(xmlPath);
        }

        // Inform the user where the settings file has been saved.
        Console.WriteLine($"QR Code generator settings exported to: {xmlPath}");
    }
}