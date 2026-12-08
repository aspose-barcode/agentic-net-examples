// Title: Generate QR barcode, export recognition state to XML, and log file paths
// Description: This example creates a QR barcode image, reads it using Aspose.BarCode, exports the reader's state to an XML file, and logs the involved file paths.
// Category-Description: Demonstrates Aspose.BarCode barcode generation, recognition, and state export operations. It showcases the use of BarcodeGenerator, BarCodeReader, and ExportToXml for QR codes, a common scenario when developers need to persist recognition results and trace processing steps. Ideal for tutorials on barcode image handling, XML state management, and simple logging in .NET applications.
// Prompt: Design a logging mechanism that records the file path used in SetBarCodeImage alongside the exported XML state.
// Tags: qr, barcode generation, barcode recognition, xml export, logging, aspose.barcode, png, console output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates barcode generation, recognition, XML state export, and logging of file paths.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR barcode, reads it, exports the reader state to XML, and logs the file paths.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary working folder
        string workFolder = Path.Combine(Path.GetTempPath(), "BarcodeLogDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Define file paths for the barcode image, exported XML, and log file
        string barcodeImagePath = Path.Combine(workFolder, "barcode.png");
        string xmlStatePath = Path.Combine(workFolder, "readerState.xml");
        string logPath = Path.Combine(workFolder, "log.txt");

        // Generate a sample QR barcode and save it as a PNG image
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample123"))
        {
            generator.Save(barcodeImagePath, BarCodeImageFormat.Png);
        }

        // Initialize a BarCodeReader, set the source image, specify decode type, and export its state to XML
        using (BarCodeReader reader = new BarCodeReader())
        {
            // Set the source image for recognition
            reader.SetBarCodeImage(barcodeImagePath);
            // Specify that we are decoding a QR code
            reader.SetBarCodeReadType(DecodeType.QR);

            // Export the recognition state to an XML file
            reader.ExportToXml(xmlStatePath);
        }

        // Build a log entry containing the image path and the exported XML path
        string logEntry = $"SetBarCodeImage Path: {barcodeImagePath}{Environment.NewLine}" +
                          $"Exported XML Path: {xmlStatePath}{Environment.NewLine}" +
                          $"Log generated at: {logPath}{Environment.NewLine}" +
                          $"---{Environment.NewLine}";

        // Append the log entry to the log file
        File.AppendAllText(logPath, logEntry);

        // Output a summary of the generated files to the console
        Console.WriteLine("Barcode image generated at:");
        Console.WriteLine(barcodeImagePath);
        Console.WriteLine("Recognition state exported to XML:");
        Console.WriteLine(xmlStatePath);
        Console.WriteLine("Log written to:");
        Console.WriteLine(logPath);
    }
}