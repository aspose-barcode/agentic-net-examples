// Title: Read QR barcode from PNG and save results to text file
// Description: Demonstrates using Aspose.BarCode BarCodeReader to read a generated QR code image, automatically configure XDimension, and write decoded data to an output text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category. It showcases the BarCodeReader class together with QualitySettings to adjust detection parameters, and the BarcodeGenerator class for creating sample barcodes. Typical use cases include automated scanning of image files, adjusting recognition settings for varying barcode dimensions, and exporting results for downstream processing. Developers often need to fine‑tune XDimension, handle multiple symbologies, and persist decoded information.
// Prompt: Read a supplied PNG barcode with BarCodeReader, set read.QualitySettings.XDimension = XDimensionMode.Auto, call ReadBarCodes(), save results to output.txt.
// Tags: qr, barcode reading, png, txt output, aspose.barcode, qualitysettings, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Sample program that generates a QR code, reads it back using BarCodeReader,
/// applies automatic XDimension detection, and writes the decoded results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the sample files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeSample_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define paths for the generated PNG image and the output text file
        string imagePath = Path.Combine(tempFolder, "sample.png");
        string outputPath = Path.Combine(tempFolder, "output.txt");

        // Generate a QR barcode containing the text "Hello Aspose" and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Hello Aspose"))
        {
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Verify that the image file was created before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"Barcode image not found at {imagePath}");
            return;
        }

        // Initialize BarCodeReader to recognize all supported barcode types from the PNG file
        using (var reader = new BarCodeReader(imagePath, DecodeType.AllSupportedTypes))
        {
            // Attempt to set XDimension to Auto if the enum value is available in the current library version
            if (Enum.TryParse<XDimensionMode>("Auto", out var autoMode))
            {
                reader.QualitySettings.XDimension = autoMode;
            }
            else
            {
                Console.WriteLine("XDimensionMode.Auto is not available in this version; using default setting.");
            }

            // Perform the barcode recognition operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write each recognition result to the output text file in "CodeType:CodeText" format
            using (var writer = new StreamWriter(outputPath, false))
            {
                foreach (var result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
        }

        // Inform the user where the results have been saved
        Console.WriteLine($"Recognition results saved to: {outputPath}");
    }
}