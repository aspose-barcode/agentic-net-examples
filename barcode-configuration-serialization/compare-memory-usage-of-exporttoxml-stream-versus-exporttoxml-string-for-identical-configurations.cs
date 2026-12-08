// Title: Compare memory usage of ExportToXml overloads in Aspose.BarCode
// Description: Demonstrates measuring the memory impact of exporting a barcode configuration to XML using a file path versus a memory stream.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class to configure a QR code and export its settings to XML. It highlights typical scenarios where developers need to persist barcode configurations and evaluate memory consumption of different ExportToXml overloads (string path vs. Stream). Useful for performance tuning and CI validation of barcode-related workflows.
// Prompt: Compare memory usage of ExportToXml(Stream) versus ExportToXml(string) for identical configurations.
// Tags: barcode, qr, export, xml, memory, aspose.barcode, generation

using System;
using System.IO;
using System.Diagnostics;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an example that measures and compares the memory usage of
/// <c>BarcodeGenerator.ExportToXml</c> when exporting to a file path versus a memory stream.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a QR code generator, exports its configuration
    /// to XML using both overloads, and reports the memory increase for each operation.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a unique temporary folder for the XML file output.
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeXmlMemTest_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);
        string xmlFilePath = Path.Combine(tempFolder, "generator.xml");

        // --------------------------------------------------------------------
        // Create a barcode generator with a sample QR code configuration.
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
        {
            // Set QR code specific parameters.
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;
            generator.Parameters.Barcode.QR.EncodeMode = QREncodeMode.Auto;

            // ------------------------------------------------------------
            // Measure memory usage for ExportToXml(string) overload.
            // ------------------------------------------------------------
            long beforeFile = GC.GetTotalMemory(true);
            generator.ExportToXml(xmlFilePath);
            long afterFile = GC.GetTotalMemory(true);
            long diffFile = afterFile - beforeFile;

            // ------------------------------------------------------------
            // Measure memory usage for ExportToXml(Stream) overload.
            // ------------------------------------------------------------
            long beforeStream = GC.GetTotalMemory(true);
            using (var ms = new MemoryStream())
            {
                generator.ExportToXml(ms);
            }
            long afterStream = GC.GetTotalMemory(true);
            long diffStream = afterStream - beforeStream;

            // ------------------------------------------------------------
            // Output the memory consumption results.
            // ------------------------------------------------------------
            Console.WriteLine($"Memory increase after ExportToXml(string): {diffFile} bytes");
            Console.WriteLine($"Memory increase after ExportToXml(Stream): {diffStream} bytes");
        }

        // --------------------------------------------------------------------
        // Clean up temporary files and directory.
        // --------------------------------------------------------------------
        try
        {
            if (File.Exists(xmlFilePath))
                File.Delete(xmlFilePath);
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program outcome.
        }
    }
}