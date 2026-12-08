// Title: Generate QR Code and Create Dockerfile for Isolated Execution
// Description: Demonstrates generating a QR Code barcode image using Aspose.BarCode and preparing a Dockerfile to run the program in a container.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on QR Code creation. It showcases the use of core API classes such as BarcodeGenerator, EncodeTypes, QRErrorLevel, and BarCodeImageFormat to produce a PNG image. Typical scenarios include embedding URLs in QR codes for marketing or authentication, and packaging the generation logic into a Docker container for reproducible, isolated execution in CI/CD pipelines.
// Prompt: Generate QR Code barcode and use Docker container to run generation in isolated environment.
// Tags: qr code, barcode generation, docker, aspose.barcode, png, .net

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a QR Code image and generates a Dockerfile
/// to run the program in an isolated container environment.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates a QR Code, saves it as PNG,
    /// and writes a Dockerfile that copies the executable into a .NET runtime container.
    /// </summary>
    static void Main()
    {
        // Define the content to encode in the QR code.
        string qrContent = "https://example.com";

        // Determine a temporary file path for the generated QR code image.
        string outputPath = Path.Combine(Path.GetTempPath(), "qr_code.png");

        // Create a BarcodeGenerator for QR encoding with the specified content.
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, qrContent))
        {
            // Configure the size of each QR module (pixel dimension).
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Set the error correction level to Medium (Level M).
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Save the generated QR code as a PNG image to the output path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR code image was saved.
        Console.WriteLine($"QR code image saved to: {outputPath}");

        // Build the Dockerfile content that will copy this executable into a .NET runtime container.
        string exeName = Path.GetFileName(Assembly.GetExecutingAssembly().Location);
        string dockerfileContent = $@"
FROM mcr.microsoft.com/dotnet/runtime:8.0
WORKDIR /app
COPY ./{exeName} ./
ENTRYPOINT [""./{exeName}""]
".Trim();

        // Write the Dockerfile to the current working directory.
        string dockerfilePath = Path.Combine(Directory.GetCurrentDirectory(), "Dockerfile");
        File.WriteAllText(dockerfilePath, dockerfileContent);

        // Notify the user that the Dockerfile has been created.
        Console.WriteLine($"Dockerfile created at: {dockerfilePath}");
    }
}