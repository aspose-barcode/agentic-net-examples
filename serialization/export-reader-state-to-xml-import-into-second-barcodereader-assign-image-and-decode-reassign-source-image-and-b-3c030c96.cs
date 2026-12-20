// Title: Export BarCodeReader state to XML and reuse for decoding
// Description: This example shows how to export a BarCodeReader's configuration to an XML file, import it into a new reader, assign the source image and decode type, and write the decoded text to a file.
// Category-Description: Demonstrates persistence and reuse of Aspose.BarCode reading settings, a common scenario when the same decoding configuration must be applied across multiple runs or shared between applications. It uses key classes such as BarCodeGenerator for image creation, BarCodeReader for decoding, and the ExportToXml/ImportFromXml methods for state management. Developers often need to serialize reader settings, reassign images, and process decoded data programmatically.
// Prompt: Export reader state to XML, import into a second BarCodeReader, assign image, and decode Reassign the source image and BarCodeReadType after import; save decoded text to a local file.
// Tags: barcode, qr, export, import, xml, readerstate, decode, aspose.barcode, file-io

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates exporting a BarCodeReader's state to XML, importing it, assigning an image,
/// decoding the barcode, and saving the decoded text to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code, exports reader settings,
    /// reimports them, decodes the barcode, and writes the result to disk.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary working directory
        string workDir = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workDir);

        // Define file paths for the barcode image, exported XML, and output text
        string barcodePath = Path.Combine(workDir, "sample.png");
        string xmlPath = Path.Combine(workDir, "readerState.xml");
        string outputTextPath = Path.Combine(workDir, "decoded.txt");

        // 1. Generate a sample QR barcode image
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "HelloWorld"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // 2. Create a BarCodeReader, configure it, and export its state to XML
        using (BarCodeReader reader = new BarCodeReader(barcodePath, DecodeType.QR))
        {
            // Optional setting example
            reader.BarcodeSettings.StripFNC = true;

            // Export the reader's configuration to an XML file
            reader.ExportToXml(xmlPath);
        }

        // Verify that the XML file was created successfully
        if (!File.Exists(xmlPath))
        {
            Console.WriteLine("Failed to export reader state to XML.");
            return;
        }

        // 3. Import the reader state from XML, assign the image and decode type, then read
        using (BarCodeReader importedReader = BarCodeReader.ImportFromXml(xmlPath))
        {
            // The image path and decode type are not stored in the XML, so set them explicitly
            importedReader.SetBarCodeImage(barcodePath);
            importedReader.SetBarCodeReadType(DecodeType.QR);

            // Perform the decoding operation
            BarCodeResult[] results = importedReader.ReadBarCodes();

            // Concatenate all decoded texts into a single string
            string allTexts = string.Empty;
            foreach (BarCodeResult result in results)
            {
                allTexts += result.CodeText + Environment.NewLine;
            }

            // Save the decoded text to a file
            File.WriteAllText(outputTextPath, allTexts);
        }

        // Inform the user where the decoded text was saved
        Console.WriteLine($"Decoded text saved to: {outputTextPath}");
    }
}