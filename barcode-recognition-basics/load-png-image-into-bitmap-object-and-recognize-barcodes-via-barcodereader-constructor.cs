// Title: Load PNG Image and Recognize Barcodes Using BarCodeReader
// Description: Demonstrates loading a PNG file into a Bitmap and using Aspose.BarCode's BarCodeReader to detect all supported barcode types.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator to create a sample barcode image and BarCodeReader to recognize barcodes from a Bitmap. Developers commonly use these APIs for automated scanning, inventory management, and data capture scenarios where images need to be processed for multiple symbologies.
// Prompt: Load a PNG image into a Bitmap object and recognize barcodes via BarCodeReader constructor.
// Tags: code128, barcode-recognition, png, barcodegenerator, barcodereader

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates a barcode image (if missing), loads it as a Bitmap,
/// and reads all supported barcodes using Aspose.BarCode's BarCodeReader.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define a temporary path for the sample barcode image.
        string imagePath = Path.Combine(Path.GetTempPath(), "sample_barcode.png");

        // Generate a sample Code128 barcode image if it does not already exist.
        if (!File.Exists(imagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Ensure the image file exists before attempting to load it.
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Image file not found: {imagePath}");
            return;
        }

        // Load the PNG file into a Bitmap object.
        using (Bitmap bitmap = new Bitmap(imagePath))
        {
            // Initialize the BarCodeReader to scan the bitmap for all supported barcode types.
            using (BarCodeReader reader = new BarCodeReader(bitmap, DecodeType.AllSupportedTypes))
            {
                Console.WriteLine("Recognition results:");
                // Iterate through each detected barcode and output its type and value.
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                }
            }
        }
    }
}