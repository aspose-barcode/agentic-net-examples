// Title: Read PDF417 Barcode from Right Half of a GIF Image and Save to Text File
// Description: Demonstrates how to use Aspose.BarCode to read a PDF417 barcode located in the right side of a GIF image and write the decoded information to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It shows how to create a BarCodeReader, limit the scanning area with a Rectangle, specify a decode type (PDF417), and export results. Developers working with image-based barcode extraction often need to focus on a region of interest to improve performance and accuracy, and this pattern illustrates the typical workflow using Bitmap, Rectangle, BarCodeReader, and StreamWriter.
// Prompt: Create BarCodeReader with GIF file, define Rectangle covering right side, set DecodeType to PDF417, store text file.
// Tags: barcode, pdf417, gif, region, recognition, aspose.barcode, text output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that reads PDF417 barcodes from the right half of a GIF image
/// and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Paths for input GIF image and output text file.
        string inputPath = "sample.gif";
        string outputPath = "result.txt";

        // Verify that the input file exists before proceeding.
        if (!File.Exists(inputPath))
        {
            Console.WriteLine($"Input file not found: {inputPath}");
            return;
        }

        // Load the GIF image into a Bitmap object.
        using (Bitmap bitmap = new Bitmap(inputPath))
        {
            // Define a rectangle that covers the right half of the image.
            int rectX = bitmap.Width / 2;          // X‑coordinate starts at the middle.
            int rectY = 0;                         // Y‑coordinate starts at the top.
            int rectWidth = bitmap.Width - rectX;  // Width spans to the right edge.
            int rectHeight = bitmap.Height;        // Height covers the full image.
            Rectangle region = new Rectangle(rectX, rectY, rectWidth, rectHeight);

            // Specify that we only want to decode PDF417 barcodes.
            BaseDecodeType decodeType = DecodeType.Pdf417;

            // Initialize the BarCodeReader with the bitmap and the desired decode type.
            using (BarCodeReader reader = new BarCodeReader(bitmap, decodeType))
            {
                // Restrict the reader to the defined region of interest.
                reader.SetBarCodeImage(bitmap, new Rectangle[] { region });

                // Perform the barcode detection and decoding.
                BarCodeResult[] results = reader.ReadBarCodes();

                // Write each decoded result to the output text file.
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    foreach (BarCodeResult result in results)
                    {
                        writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                    }
                }

                // Inform the user about the operation outcome.
                Console.WriteLine($"Decoded {results.Length} barcode(s). Output written to {outputPath}");
            }
        }
    }
}