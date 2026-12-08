// Title: Read Swiss Post Domestic Mail barcode and save identifier to text file
// Description: Demonstrates how to read a Swiss Post Domestic Mail barcode from a PNG image using BarCodeReader with DecodeType.SwissPostParcel and write the extracted identifier to a text file.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with specific DecodeType settings to extract data from Swiss Post parcel barcodes. It shows typical steps such as loading an image, configuring the decode type, reading the barcode, and persisting the result. Developers working with postal barcode standards often need to automate data extraction for mail processing systems.
// Prompt: Read a Swiss Post Domestic Mail PNG using BarCodeReader with DecodeType.SwissPostParcel and save the identifier to a txt file.
// Tags: barcode, swisspost, recognition, png, txt, aspose.barcode, decode, read, write

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that reads a Swiss Post Domestic Mail barcode from an image
/// and saves the extracted identifier to a text file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Paths for the source image and the output text file
        string imagePath = "SwissPostDomestic.png";
        string outputPath = "identifier.txt";

        // If the image does not exist, generate a sample Swiss Post Domestic Mail barcode
        if (!File.Exists(imagePath))
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "98.34.123456.12345678"))
            {
                // Configure barcode appearance
                generator.Parameters.Barcode.XDimension.Pixels = 2f;
                generator.Parameters.Barcode.BarHeight.Pixels = 40f;

                // Save the generated barcode as a PNG image
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }
        }

        // Set the decode type to Swiss Post Parcel for recognition
        BaseDecodeType decodeType = DecodeType.SwissPostParcel;

        // Create a reader for the image with the specified decode type
        using (var reader = new BarCodeReader(imagePath, decodeType))
        {
            // Read all barcodes found in the image
            BarCodeResult[] results = reader.ReadBarCodes();

            // If a barcode was detected and contains text, write it to the output file
            if (results.Length > 0 && !string.IsNullOrEmpty(results[0].CodeText))
            {
                string identifier = results[0].CodeText;
                File.WriteAllText(outputPath, identifier);
                Console.WriteLine($"Identifier saved to '{outputPath}': {identifier}");
            }
            else
            {
                Console.WriteLine("No barcode detected in the image.");
            }
        }
    }
}