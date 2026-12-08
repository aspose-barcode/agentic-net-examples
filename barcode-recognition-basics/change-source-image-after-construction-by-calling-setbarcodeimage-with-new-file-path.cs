// Title: Changing BarCodeReader source image at runtime
// Description: Demonstrates how to switch the input image of a BarCodeReader after it has been constructed by calling SetBarCodeImage with a new file path.
// Category-Description: This example belongs to the Aspose.BarCode image recognition category. It shows how to use the BarCodeReader class to read barcodes from different images without recreating the reader instance. Typical use cases include processing multiple images in a batch or dynamically changing the source image in response to user actions. Developers often need to know how to reuse a reader for performance or resource‑management reasons, and the SetBarCodeImage method is the key API for this scenario.
// Prompt: Change the source image after construction by calling SetBarCodeImage with a new file path.
// Tags: barcode symbology, image source change, setbarcodeimage, aspose.barcode, generation, recognition, png, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates two barcode images, then reads them using a single
/// <see cref="BarCodeReader"/> instance, switching the source image via <c>SetBarCodeImage</c>.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates temporary barcode images, reads them,
    /// and cleans up the temporary files.
    /// </summary>
    static void Main()
    {
        // Create a temporary folder for sample images
        string tempFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the two barcode images
        string code128Path = Path.Combine(tempFolder, "code128.png");
        string qrPath = Path.Combine(tempFolder, "qr.png");

        // Generate the first barcode (Code128) and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ABC123"))
        {
            generator.Save(code128Path, BarCodeImageFormat.Png);
        }

        // Generate the second barcode (QR) and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "https://example.com"))
        {
            generator.Save(qrPath, BarCodeImageFormat.Png);
        }

        // Verify that both image files were created successfully
        if (!File.Exists(code128Path) || !File.Exists(qrPath))
        {
            Console.WriteLine("Failed to create sample barcode images.");
            return;
        }

        // Create a BarCodeReader without specifying an initial image
        using (var reader = new BarCodeReader())
        {
            // Set the reader to the first image and read its barcodes
            reader.SetBarCodeImage(code128Path);
            Console.WriteLine("Reading from first image:");
            foreach (var result in reader.ReadBarCodes())
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }

            // Change the source image to the second file and read its barcodes
            reader.SetBarCodeImage(qrPath);
            Console.WriteLine("Reading from second image:");
            foreach (var result in reader.ReadBarCodes())
            {
                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
            }
        }

        // Clean up temporary files and directory
        try
        {
            File.Delete(code128Path);
            File.Delete(qrPath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored - cleanup failure should not affect program outcome
        }
    }
}