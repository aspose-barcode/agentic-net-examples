// Title: Decode a Code128 barcode with small XDimension and save results to a text file
// Description: This example loads a generated Code128 barcode image, sets the reader's XDimension to Small, decodes the barcode, and writes the decoded information to a text file.
// Category-Description: Demonstrates Aspose.BarCode barcode recognition techniques, focusing on XDimension configuration. The example uses BarcodeGenerator to create a barcode, BarCodeReader with QualitySettings.XDimension to control scanning resolution, and standard .NET I/O to persist results. Developers working with barcode scanning, image preprocessing, or custom decoding settings will find this pattern useful for reliable barcode extraction in automated workflows.
// Prompt: Load a barcode image, set XDimension to Small, decode, and save results to a text file.
// Tags: code128, barcode, decoding, xdimension, textfile, aspose.barcode, generation, recognition

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Sample program that generates a Code128 barcode, reads it with a small XDimension setting,
/// and writes the decoding results to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for demo files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the barcode image and the result text file
        string barcodePath = Path.Combine(tempFolder, "sample.png");
        string resultPath = Path.Combine(tempFolder, "result.txt");

        // Generate a Code128 barcode image and save it as PNG
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456789"))
        {
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Ensure the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
            return;
        }

        // Initialize the barcode reader for Code128 and configure XDimension to Small
        using (var reader = new BarCodeReader(barcodePath, DecodeType.Code128))
        {
            reader.QualitySettings.XDimension = XDimensionMode.Small;

            // Perform the decoding operation
            BarCodeResult[] results = reader.ReadBarCodes();

            // Write decoding results to the text file
            using (var writer = new StreamWriter(resultPath, false))
            {
                writer.WriteLine($"Barcodes read: {results.Length}");
                foreach (BarCodeResult result in results)
                {
                    writer.WriteLine($"{result.CodeTypeName}:{result.CodeText}");
                }
            }
        }

        // Inform the user that processing is complete
        Console.WriteLine("Decoding completed. Results saved to: " + resultPath);
    }
}