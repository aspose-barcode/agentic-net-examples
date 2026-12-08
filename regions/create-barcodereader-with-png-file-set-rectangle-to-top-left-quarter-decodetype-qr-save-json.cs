// Title: Read QR Code from PNG using BarCodeReader and Export Results to JSON
// Description: Generates a QR code image, reads it from the top‑left quarter of the image using BarCodeReader, and writes the decoded information to a JSON file.
// Category-Description: This example demonstrates the Aspose.BarCode reading workflow, focusing on region‑based decoding. It showcases how to create a BarcodeGenerator, load the image with Aspose.Drawing.Bitmap, configure BarCodeReader with a specific DecodeType (QR), limit the scanning area using a Rectangle, and serialize the results to JSON. Developers working with barcode scanning, image preprocessing, or custom output formats will find these API classes (BarcodeGenerator, BarCodeReader, BarCodeResult) and patterns useful.
// Prompt: Create BarCodeReader with PNG file, set Rectangle to top‑left quarter, DecodeType QR, save JSON.
// Tags: barcode, qr, read, json, aspose.barcode, rectangle, region, decode, png

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a QR code, reading it from a specific region,
/// and exporting the decoded data to a JSON file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR code image, reads it from the
    /// top‑left quarter of the image, and writes the decoding results to JSON.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary working folder
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the generated PNG image and the resulting JSON file
        string imagePath = Path.Combine(tempFolder, "sample_qr.png");
        string jsonPath = Path.Combine(tempFolder, "result.json");

        // --------------------------------------------------------------------
        // Generate a QR code image and save it as PNG
        // --------------------------------------------------------------------
        var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello World");
        generator.Save(imagePath, BarCodeImageFormat.Png);

        // Verify that the image was created successfully
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // --------------------------------------------------------------------
        // Load the image to obtain its dimensions for region calculation
        // --------------------------------------------------------------------
        using (Bitmap bmp = new Bitmap(imagePath))
        {
            int halfWidth = bmp.Width / 2;
            int halfHeight = bmp.Height / 2;

            // Define the top‑left quarter rectangle (region of interest)
            Rectangle topLeftQuarter = new Rectangle(0, 0, halfWidth, halfHeight);

            // ----------------------------------------------------------------
            // Initialize BarCodeReader for QR decoding
            // ----------------------------------------------------------------
            BaseDecodeType decodeType = DecodeType.QR;
            using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
            {
                // Restrict scanning to the defined rectangle
                reader.SetBarCodeImage(bmp, new Rectangle[] { topLeftQuarter });

                // Perform the barcode reading operation
                BarCodeResult[] results = reader.ReadBarCodes();

                // ----------------------------------------------------------------
                // Build a JSON representation of the decoding results
                // ----------------------------------------------------------------
                var sb = new StringBuilder();
                sb.AppendLine("{");
                sb.AppendLine("  \"Barcodes\": [");
                for (int i = 0; i < results.Length; i++)
                {
                    var res = results[i];
                    var rect = res.Region.Rectangle;
                    sb.AppendLine("    {");
                    sb.AppendLine($"      \"CodeType\": \"{res.CodeTypeName}\",");
                    sb.AppendLine($"      \"CodeText\": \"{res.CodeText}\",");
                    sb.AppendLine($"      \"ReadingQuality\": {res.ReadingQuality},");
                    sb.AppendLine("      \"Region\": {");
                    sb.AppendLine($"        \"X\": {rect.X},");
                    sb.AppendLine($"        \"Y\": {rect.Y},");
                    sb.AppendLine($"        \"Width\": {rect.Width},");
                    sb.AppendLine($"        \"Height\": {rect.Height}");
                    sb.AppendLine("      }");
                    sb.Append("    }");
                    if (i < results.Length - 1) sb.AppendLine(",");
                    else sb.AppendLine();
                }
                sb.AppendLine("  ]");
                sb.AppendLine("}");

                // Save the JSON string to the output file
                File.WriteAllText(jsonPath, sb.ToString());

                Console.WriteLine($"JSON result saved to: {jsonPath}");
            }
        }

        // Optional cleanup: delete the generated PNG image
        // File.Delete(imagePath);
    }
}