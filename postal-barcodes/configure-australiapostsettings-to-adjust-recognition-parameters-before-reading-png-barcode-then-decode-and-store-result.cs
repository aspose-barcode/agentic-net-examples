// Title: Australia Post Barcode Generation and Recognition with Custom Settings
// Description: Demonstrates generating an Australia Post barcode, configuring recognition parameters, decoding the PNG image, and saving the results.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It showcases the use of BarcodeGenerator for creating barcodes and BarCodeReader for decoding them, focusing on Australia Post symbology. Developers working with postal services often need to customize settings such as customer information interpretation and pattern handling; this snippet illustrates those typical use cases.
// Prompt: Configure AustraliaPostSettings to adjust recognition parameters before reading a PNG barcode, then decode and store results.
// Tags: australia post, barcode generation, barcode recognition, png, csharp, aspose.barcode

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that generates an Australia Post barcode, applies custom
/// recognition settings, reads the barcode from a PNG file, and writes the
/// decoded information to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Create a unique temporary folder for the demo files
        // --------------------------------------------------------------------
        string tempFolder = Path.Combine(Path.GetTempPath(), "AustraliaPostDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Paths for the generated barcode image and the decode result file
        string barcodePath = Path.Combine(tempFolder, "AustraliaPost.png");
        string resultPath = Path.Combine(tempFolder, "DecodeResult.txt");

        // Sample Australia Post code text (FCC=62, DPID=01234567, customer info "AB")
        string codeText = "6201234567AB";

        // --------------------------------------------------------------------
        // Generate the Australia Post barcode and save it as PNG
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, codeText))
        {
            // Set visual parameters
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;

            // Use CTable encoding for customer information
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

            // Save the barcode image
            generator.Save(barcodePath, BarCodeImageFormat.Png);
        }

        // Verify that the barcode image was created successfully
        if (!File.Exists(barcodePath))
        {
            Console.WriteLine("Barcode image not found: " + barcodePath);
            return;
        }

        // --------------------------------------------------------------------
        // Read the barcode using custom AustraliaPost recognition settings
        // --------------------------------------------------------------------
        using (var reader = new BarCodeReader(barcodePath, DecodeType.AustraliaPost))
        {
            // Configure recognition parameters specific to Australia Post
            reader.BarcodeSettings.AustraliaPost.CustomerInformationInterpretingType = CustomerInformationInterpretingType.CTable;
            reader.BarcodeSettings.AustraliaPost.IgnoreEndingFillingPatternsForCTable = true;

            var sb = new StringBuilder();

            // Iterate through all detected barcodes (normally one for this demo)
            foreach (BarCodeResult result in reader.ReadBarCodes())
            {
                sb.AppendLine($"CodeType: {result.CodeTypeName}");
                sb.AppendLine($"CodeText: {result.CodeText}");
            }

            // Write the decoded information to a text file
            File.WriteAllText(resultPath, sb.ToString());
        }

        // Output the locations of the generated files
        Console.WriteLine("Barcode generated at: " + barcodePath);
        Console.WriteLine("Decode results saved at: " + resultPath);
    }
}