// Title: Read barcode text and symbology from a JPEG image using BarCodeReader
// Description: Demonstrates generating a Code128 barcode, saving it as a JPEG, and then reading the barcode text and symbology type from the image with Aspose.BarCode's BarCodeReader.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation and recognition category. It showcases the use of BarcodeGenerator to create barcodes and BarCodeReader to extract information from image files. Developers commonly use these APIs for automated scanning, inventory management, and document processing where barcode data must be read from stored images.
// Prompt: Read barcode code text and symbology type from a JPEG image using BarCodeReader.
// Tags: barcode, symbology, read, jpeg, aspose.barcode, barcodereader, generation, code128

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that creates a barcode image and reads its content using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, saves it as JPEG, reads it back, and outputs the decoded information.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder to store the sample image
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Full path for the generated JPEG image
        string imagePath = Path.Combine(tempFolder, "sample.jpg");

        // Generate a Code128 barcode with sample data and save it as a JPEG file
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
        {
            // Set the X-dimension (module width) to 4 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;
            generator.Save(imagePath, BarCodeImageFormat.Jpeg);
        }

        // Verify that the image was successfully created
        if (!File.Exists(imagePath))
        {
            Console.WriteLine("Failed to create barcode image.");
            return;
        }

        // Initialize the reader to decode all supported barcode types from the JPEG image
        BaseDecodeType decodeType = DecodeType.AllSupportedTypes;
        using (BarCodeReader reader = new BarCodeReader(imagePath, decodeType))
        {
            // Perform the decoding operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Output the results
            if (results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
            }
            else
            {
                foreach (BarCodeResult result in results)
                {
                    Console.WriteLine($"Code Text: {result.CodeText}");
                    Console.WriteLine($"Symbology Type: {result.CodeTypeName}");
                }
            }
        }

        // Attempt to clean up the temporary files and folder
        try
        {
            File.Delete(imagePath);
            Directory.Delete(tempFolder);
        }
        catch
        {
            // Ignored – cleanup failures should not affect program execution
        }
    }
}