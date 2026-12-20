// Title: Load bitmap, define region, decode QR barcode and generate report
// Description: Demonstrates loading a generated QR barcode image, defining a region that covers the whole image, decoding the barcode, and saving the decoded text along with its region coordinates to a text file.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing how to use BarcodeGenerator to create a barcode image and BarCodeReader with SetBarCodeImage and SetBarCodeReadType to decode it. Typical use cases include automated scanning of generated barcodes, extracting data and location information for further processing, and reporting. Developers often need to work with Bitmap images, define specific regions, and retrieve barcode results using classes like BarcodeGenerator, BarCodeReader, and DecodeType.
// Prompt: Load bitmap, define Rectangle, call SetBarCodeImage, set BarCodeReadType to DecodeType, save text and region rectangle to report.txt.
// Tags: qr, decode, png, barcodegenerator, barcodereader, setbarcodeimage, setbarcodereadtype

using System;
using System.IO;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates a QR barcode, reads it from a bitmap,
/// and writes the decoded text and region information to a report file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a temporary working folder to store the barcode image and report.
        string workFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Define file paths for the generated barcode image and the output report.
        string barcodePath = Path.Combine(workFolder, "barcode.png");
        string reportPath = Path.Combine(workFolder, "report.txt");

        // Generate a sample QR barcode image and save it as PNG.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Hello"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was successfully created.
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Load the bitmap from the saved image and define a rectangle that covers the entire image.
        using (Aspose.Drawing.Bitmap bitmap = new Aspose.Drawing.Bitmap(barcodePath))
        {
            Rectangle region = new Rectangle(0, 0, bitmap.Width, bitmap.Height);

            // Initialize a BarCodeReader, set the image and the desired decode type, then read barcodes.
            using (BarCodeReader reader = new BarCodeReader())
            {
                reader.SetBarCodeImage(bitmap, region);
                reader.SetBarCodeReadType(DecodeType.QR);

                // Open a StreamWriter to create the report file.
                using (StreamWriter reportWriter = new StreamWriter(reportPath, false))
                {
                    // Iterate through all detected barcode results.
                    foreach (BarCodeResult result in reader.ReadBarCodes())
                    {
                        // Retrieve the decoded text; use empty string if null.
                        string codeText = result.CodeText ?? string.Empty;

                        // Extract the region rectangle of the detected barcode.
                        var rect = result.Region.Rectangle;
                        string rectInfo = $"X={rect.X},Y={rect.Y},Width={rect.Width},Height={rect.Height}";

                        // Compose a line with the barcode text and its region information.
                        string line = $"CodeText: {codeText}; Region: {rectInfo}";

                        // Write the line to the report file and also output to console.
                        reportWriter.WriteLine(line);
                        Console.WriteLine(line);
                    }
                }
            }
        }

        // Inform the user where the report has been saved.
        Console.WriteLine($"Report written to: {reportPath}");
    }
}