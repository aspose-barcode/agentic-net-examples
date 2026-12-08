// Title: Multi-Region QR Code Detection with Overlapping Rectangles
// Description: Demonstrates loading a bitmap, defining overlapping regions, and decoding multiple barcode types using Aspose.BarCode's MultiDecode feature.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader, SetBarCodeImage with an array of Rectangle regions, and SetBarCodeReadType to decode several symbologies in a single image. Typical use cases include scanning documents where barcodes may appear in different or overlapping areas, requiring region‑based processing. Developers often need to specify target regions, select multiple decode types, and extract positional data such as angle and corner points.
// Prompt: Load bitmap, define overlapping Rectangles, call SetBarCodeImage with array, BarCodeReadType MultiDecodeType, save region points and angle to report.txt.
// Tags: qr,code128,datamatrix,barcode,recognition,multidecode,region,overlap,aspose.barcode,csharp

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a QR barcode, defines overlapping detection regions,
/// reads multiple barcode types from those regions, and writes a detailed report.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a barcode image, sets up overlapping rectangles,
    /// performs multi‑type decoding, and writes results to a text file.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary working folder for generated files
        // --------------------------------------------------------------------
        string workFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(workFolder);

        // Paths for the barcode image and the textual report
        string barcodePath = Path.Combine(workFolder, "sample.png");
        string reportPath = Path.Combine(workFolder, "report.txt");

        // --------------------------------------------------------------------
        // Generate a sample QR barcode image and save it as PNG
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "SampleText"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Load the bitmap and define two overlapping rectangles (regions of interest)
        // --------------------------------------------------------------------
        using (var bmp = new Bitmap(barcodePath))
        {
            var rect1 = new Rectangle(0, 0, 120, 120);
            var rect2 = new Rectangle(60, 60, 120, 120); // overlaps with rect1

            // ----------------------------------------------------------------
            // Create a BarCodeReader, assign the image and target regions,
            // and specify the barcode types to decode (multi‑decode mode)
            // ----------------------------------------------------------------
            using (var reader = new BarCodeReader())
            {
                reader.SetBarCodeImage(bmp, new Rectangle[] { rect1, rect2 });
                reader.SetBarCodeReadType(DecodeType.QR, DecodeType.Code128, DecodeType.DataMatrix);

                // Perform the decoding operation
                var results = reader.ReadBarCodes();

                var sb = new StringBuilder();

                // ----------------------------------------------------------------
                // Iterate over each detection result and collect details
                // ----------------------------------------------------------------
                foreach (var result in results)
                {
                    sb.AppendLine($"CodeType: {result.CodeTypeName}");
                    sb.AppendLine($"CodeText: {result.CodeText}");
                    sb.AppendLine($"Angle: {result.Region.Angle}");

                    var points = result.Region.Points;
                    sb.Append("Points: ");
                    for (int i = 0; i < points.Length; i++)
                    {
                        sb.Append($"({points[i].X},{points[i].Y})");
                        if (i < points.Length - 1) sb.Append(", ");
                    }
                    sb.AppendLine();
                    sb.AppendLine(new string('-', 40));
                }

                // ----------------------------------------------------------------
                // Write the collected information to the report file
                // ----------------------------------------------------------------
                File.WriteAllText(reportPath, sb.ToString());
                Console.WriteLine($"Report written to: {reportPath}");
            }
        }
    }
}