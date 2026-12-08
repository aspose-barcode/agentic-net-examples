// Title: Load bitmap, define regions, decode multiple barcode types, and save report
// Description: Demonstrates loading a barcode image, specifying multiple detection regions, decoding several symbologies, and writing the results with region coordinates to a text file.
// Category-Description: This example belongs to the Aspose.BarCode reading operations collection. It showcases the BarCodeReader class, the SetBarCodeImage method with region arrays, and the SetBarCodeReadType method for multi‑symbology decoding. Typical use cases include processing scanned documents where barcodes may appear in different areas, requiring selective region analysis and reporting of decoded values. Developers often need to extract barcode data from specific image sections and generate logs for further processing.
// Prompt: Load bitmap, define Rectangles, call SetBarCodeImage with array, BarCodeReadType MultiDecodeType, save text and region points to report.txt.
// Tags: barcode, reading, multiregion, multidecode, report, aspose.barcode, code128, qr, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates loading a barcode image, defining multiple regions for detection,
/// decoding several barcode types, and writing the results to a report file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a barcode, reads it from defined regions,
    /// and outputs the decoded information along with region coordinates to a text file.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for output files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated barcode image and the report
        string barcodePath = Path.Combine(tempFolder, "barcode.png");
        string reportPath = Path.Combine(tempFolder, "report.txt");

        // Generate a simple Code128 barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Load the generated bitmap for reading
        using (var bitmap = new Bitmap(barcodePath))
        {
            // Define two target rectangles: the full image and a centered sub‑region
            var rectFull = new Rectangle(0, 0, bitmap.Width, bitmap.Height);
            var rectPartial = new Rectangle(bitmap.Width / 4, bitmap.Height / 4, bitmap.Width / 2, bitmap.Height / 2);
            var regions = new Rectangle[] { rectFull, rectPartial };

            // Initialize the barcode reader and assign the image with the region array
            using (var reader = new BarCodeReader())
            {
                reader.SetBarCodeImage(bitmap, regions);

                // Configure the reader to decode both Code128 and QR symbologies
                reader.SetBarCodeReadType(DecodeType.Code128, DecodeType.QR);

                // Perform the barcode detection within the specified regions
                var results = reader.ReadBarCodes();

                // Write each detection result to the report file
                using (var writer = new StreamWriter(reportPath, false))
                {
                    foreach (var result in results)
                    {
                        var bounds = result.Region.Rectangle;
                        writer.WriteLine($"CodeText: {result.CodeText}");
                        writer.WriteLine($"CodeType: {result.CodeTypeName}");
                        writer.WriteLine($"Region: X={bounds.X}, Y={bounds.Y}, Width={bounds.Width}, Height={bounds.Height}");
                        writer.WriteLine("---");
                    }
                }
            }
        }

        // Inform the user where the report has been saved
        Console.WriteLine($"Report written to: {reportPath}");
    }
}