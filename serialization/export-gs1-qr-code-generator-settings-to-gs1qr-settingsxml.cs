// Title: Export GS1 QR Code Generator Settings to XML
// Description: Demonstrates how to export the configuration of a GS1 QR Code generator to an XML file using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to configure a BarcodeGenerator for GS1 QR symbology, adjust QR error correction level, and persist the generator's settings to an XML file. Developers working with barcode creation often need to save and reuse generator configurations; the key API classes involved are BarcodeGenerator, EncodeTypes, and QRErrorLevel. Typical use cases include batch processing, configuration versioning, and integration with external systems that consume barcode settings.
// Prompt: Export the GS1 QR Code generator settings to "gs1qr_settings.xml".
// Tags: gs1qr,qr code,export,xml,settings,aspose.barcode,generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a GS1 QR Code generator, configures its settings,
/// and exports those settings to an XML file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output XML file path.
        const string xmlPath = "gs1qr_settings.xml";

        // Remove any existing file to ensure a clean export.
        if (File.Exists(xmlPath))
        {
            File.Delete(xmlPath);
        }

        // Initialize the barcode generator for GS1 QR symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1QR))
        {
            // Set the GS1 QR code data (including Application Identifiers).
            generator.CodeText = "(01)12345678901231(21)ABC123";

            // Configure the QR error correction level to Medium (Level M).
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Export the current generator settings to the specified XML file.
            generator.ExportToXml(xmlPath);
        }

        // Inform the user that the export was successful.
        Console.WriteLine($"GS1 QR Code generator settings exported to {xmlPath}");
    }
}