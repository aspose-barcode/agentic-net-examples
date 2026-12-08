// Title: Generate QR barcode and log generation details to JSON
// Description: Demonstrates creating a QR barcode with Aspose.BarCode, saving the image, and recording the parameters and outcome in a structured JSON log file.
// Category-Description: This example belongs to the Aspose.BarCode generation and logging category. It showcases the use of BarcodeGenerator, EncodeTypes, and image format classes to produce barcodes, while also illustrating how to capture execution details in JSON for auditing or debugging. Developers working with barcode creation, customization, and automated reporting will find this pattern useful for integrating barcode generation into CI pipelines or backend services.
// Prompt: Implement logging of barcode generation parameters and outcomes to a structured JSON log file.
// Tags: qr,barcode generation,json logging,aspose.barcode,output image,encode types

using System;
using System.IO;
using System.Text.Json;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a QR barcode, saves it as an image, and logs the operation details to a JSON file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Performs barcode generation and logging.
    /// </summary>
    static void Main()
    {
        // Prepare the output directory where the image and log will be stored
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Define the path for the JSON log file
        string logPath = Path.Combine(outputDir, "barcode_log.json");

        // Sample barcode data
        string symbologyName = "QR";
        string codeText = "Sample QR Code";

        // Resolve the symbology name to the corresponding EncodeTypes value using reflection
        FieldInfo field = typeof(EncodeTypes).GetField(symbologyName);
        if (field == null)
        {
            Console.WriteLine($"Unknown symbology: {symbologyName}");
            return;
        }
        BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

        // Define the output image file path
        string imagePath = Path.Combine(outputDir, $"sample_{symbologyName.ToLower()}.png");

        bool success = false;
        string errorMessage = null;

        try
        {
            // Generate the barcode with the specified symbology and text
            using (BarcodeGenerator generator = new BarcodeGenerator(encodeType, codeText))
            {
                // Configure barcode appearance and layout parameters
                generator.Parameters.Barcode.XDimension.Point = 2f;
                generator.Parameters.Barcode.BarHeight.Point = 50f;
                generator.Parameters.Barcode.Padding.Left.Point = 5f;
                generator.Parameters.Barcode.Padding.Top.Point = 5f;
                generator.Parameters.Barcode.Padding.Right.Point = 5f;
                generator.Parameters.Barcode.Padding.Bottom.Point = 5f;
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                generator.Parameters.BackColor = Aspose.Drawing.Color.White;

                // Save the generated barcode image as PNG
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }

            success = true;
        }
        catch (Exception ex)
        {
            // Capture any errors that occur during barcode generation
            success = false;
            errorMessage = ex.Message;
            Console.WriteLine($"Error generating barcode: {ex.Message}");
        }

        // Build a log entry containing timestamp, input parameters, output path, and status
        var logEntry = new
        {
            Timestamp = DateTime.UtcNow,
            Symbology = symbologyName,
            CodeText = codeText,
            OutputPath = imagePath,
            Success = success,
            ErrorMessage = errorMessage
        };

        // Serialize the log entry to JSON and append it to the log file
        string json = JsonSerializer.Serialize(logEntry);
        File.AppendAllText(logPath, json + Environment.NewLine);
    }
}