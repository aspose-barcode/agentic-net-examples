// Title: Logging Wrapper for Barcode XML Export/Import Operations
// Description: Demonstrates how to wrap Aspose.BarCode ExportToXml and ImportFromXml methods with logging that records timestamps and file paths.
// Category-Description: This example belongs to the Aspose.BarCode XML serialization category, showcasing how to persist and restore barcode generator and reader configurations using ExportToXml/ImportFromXml. It highlights the use of BarcodeGenerator, BarCodeReader, and related settings, a common requirement for developers who need to store barcode setup for later reuse or debugging.
// Prompt: Create a logging wrapper around ExportToXml and ImportFromXml to record timestamps and file paths.
// Tags: barcode, symbology, export, import, xml, logging, aspose.barcode, qr, reader, generator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Simple logger that appends timestamped messages to a temporary log file.
/// </summary>
class Logger
{
    private static readonly string LogFilePath = Path.Combine(Path.GetTempPath(), "BarcodeLog.txt");

    /// <summary>
    /// Appends a message with an ISO‑8601 timestamp to the log file.
    /// </summary>
    /// <param name="message">The message to log.</param>
    public static void Log(string message)
    {
        string entry = $"[{DateTime.Now:O}] {message}{Environment.NewLine}";
        File.AppendAllText(LogFilePath, entry);
    }

    /// <summary>
    /// Returns the full path of the log file.
    /// </summary>
    public static string GetLogPath() => LogFilePath;
}

/// <summary>
/// Helper methods that wrap Aspose.BarCode XML export/import calls with logging.
/// </summary>
static class BarcodeXmlHelper
{
    /// <summary>
    /// Exports a <see cref="BarcodeGenerator"/> configuration to XML and logs the operation.
    /// </summary>
    /// <param name="generator">The generator whose settings are exported.</param>
    /// <param name="xmlPath">Destination XML file path.</param>
    public static void ExportGeneratorToXml(BarcodeGenerator generator, string xmlPath)
    {
        Logger.Log($"ExportGeneratorToXml start - Path: {xmlPath}");
        generator.ExportToXml(xmlPath);
        Logger.Log($"ExportGeneratorToXml completed - Path: {xmlPath}");
    }

    /// <summary>
    /// Imports a <see cref="BarcodeGenerator"/> configuration from XML and logs the operation.
    /// </summary>
    /// <param name="xmlPath">Source XML file path.</param>
    /// <returns>A new <see cref="BarcodeGenerator"/> instance populated from the XML.</returns>
    public static BarcodeGenerator ImportGeneratorFromXml(string xmlPath)
    {
        Logger.Log($"ImportGeneratorFromXml start - Path: {xmlPath}");
        BarcodeGenerator gen = BarcodeGenerator.ImportFromXml(xmlPath);
        Logger.Log($"ImportGeneratorFromXml completed - Path: {xmlPath}");
        return gen;
    }

    /// <summary>
    /// Exports a <see cref="BarCodeReader"/> configuration to XML and logs the operation.
    /// </summary>
    /// <param name="reader">The reader whose settings are exported.</param>
    /// <param name="xmlPath">Destination XML file path.</param>
    public static void ExportReaderToXml(BarCodeReader reader, string xmlPath)
    {
        Logger.Log($"ExportReaderToXml start - Path: {xmlPath}");
        reader.ExportToXml(xmlPath);
        Logger.Log($"ExportReaderToXml completed - Path: {xmlPath}");
    }

    /// <summary>
    /// Imports a <see cref="BarCodeReader"/> configuration from XML and logs the operation.
    /// </summary>
    /// <param name="xmlPath">Source XML file path.</param>
    /// <returns>A new <see cref="BarCodeReader"/> instance populated from the XML.</returns>
    public static BarCodeReader ImportReaderFromXml(string xmlPath)
    {
        Logger.Log($"ImportReaderFromXml start - Path: {xmlPath}");
        BarCodeReader rdr = BarCodeReader.ImportFromXml(xmlPath);
        Logger.Log($"ImportReaderFromXml completed - Path: {xmlPath}");
        return rdr;
    }
}

/// <summary>
/// Demonstrates creating, exporting, importing, and using barcode generator and reader objects with logging.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demo application.
    /// </summary>
    static void Main()
    {
        // Prepare a unique working directory for temporary files.
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for XML configurations and the generated barcode image.
        string generatorXml = Path.Combine(workDir, "generator.xml");
        string barcodeImage = Path.Combine(workDir, "barcode.png");
        string readerXml = Path.Combine(workDir, "reader.xml");

        // 1. Create a BarcodeGenerator, configure it, export its settings to XML, then import and generate an image.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample123"))
        {
            // Adjust QR code dimensions and encoding.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.QR.ECIEncoding = ECIEncodings.UTF8;

            // Export the generator configuration to XML with logging.
            BarcodeXmlHelper.ExportGeneratorToXml(generator, generatorXml);
        }

        // Import the previously saved configuration and generate a PNG image.
        using (var importedGen = BarcodeXmlHelper.ImportGeneratorFromXml(generatorXml))
        {
            importedGen.Save(barcodeImage, BarCodeImageFormat.Png);
            Logger.Log($"Barcode image saved to {barcodeImage}");
        }

        // 2. Create a BarCodeReader for the generated image, configure it, export its state to XML, then import and read the barcode.
        using (var reader = new BarCodeReader(barcodeImage, DecodeType.QR))
        {
            // Configure reader settings.
            reader.BarcodeSettings.StripFNC = true;
            reader.QualitySettings = QualitySettings.HighPerformance;

            // Export the reader configuration to XML with logging.
            BarcodeXmlHelper.ExportReaderToXml(reader, readerXml);
        }

        // Import the reader configuration, associate the image, and perform decoding.
        using (var importedReader = BarcodeXmlHelper.ImportReaderFromXml(readerXml))
        {
            importedReader.SetBarCodeImage(barcodeImage);
            importedReader.SetBarCodeReadType(DecodeType.QR);

            BarCodeResult[] results = importedReader.ReadBarCodes();
            Logger.Log($"Barcodes read count: {results.Length}");
            foreach (var result in results)
            {
                Logger.Log($"Detected: Type={result.CodeTypeName}, Text={result.CodeText}");
            }
        }

        // Output the locations of the log file and working directory for user reference.
        Console.WriteLine("Demo completed.");
        Console.WriteLine($"Log file: {Logger.GetLogPath()}");
        Console.WriteLine($"Working directory: {workDir}");
    }
}