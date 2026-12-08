// Title: Barcode Generation with Rotation Angle Validation
// Description: Demonstrates generating a barcode image with a specified rotation angle and handling invalid angle values.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class to create Code128 barcodes, apply rotation, and save them as PNG images. It illustrates typical use cases such as customizing barcode orientation for printing or UI display, and includes error handling for out‑of‑range rotation angles—common requirements for developers working with barcode imaging APIs.
// Prompt: Implement error handling for invalid RotationAngle values exceeding 360 degrees when generating barcode images.
// Tags: barcode symbology, rotation, error handling, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

namespace BarcodeRotationDemo
{
    /// <summary>
    /// Provides a demo that generates Code128 barcodes with a configurable rotation angle.
    /// Includes validation to ensure the rotation angle stays within the supported range.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Entry point of the demo. Creates an output folder, generates a valid barcode,
        /// attempts to generate an invalid one, and reports any errors.
        /// </summary>
        /// <param name="args">Command‑line arguments (not used).</param>
        static void Main(string[] args)
        {
            // Create a unique temporary directory for the generated barcode images.
            string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeRotationDemo_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(outputDir);

            // Generate a barcode with a valid rotation angle (90 degrees).
            GenerateBarcode(outputDir, "ValidAngle", 90f);

            // Attempt to generate a barcode with an invalid rotation angle (400 degrees) and handle the exception.
            try
            {
                GenerateBarcode(outputDir, "InvalidAngle", 400f);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }

            // Inform the user where the barcode images have been saved.
            Console.WriteLine($"Barcodes saved to: {outputDir}");
        }

        /// <summary>
        /// Generates a Code128 barcode image with the specified rotation angle and saves it as a PNG file.
        /// </summary>
        /// <param name="folder">The directory where the image will be saved.</param>
        /// <param name="fileName">Base name for the output file (without extension).</param>
        /// <param name="rotationAngle">Rotation angle in degrees; must be between -360 and 360.</param>
        private static void GenerateBarcode(string folder, string fileName, float rotationAngle)
        {
            // Validate the rotation angle to prevent out‑of‑range values.
            if (rotationAngle < -360f || rotationAngle > 360f)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(rotationAngle),
                    rotationAngle,
                    "RotationAngle must be between -360 and 360 degrees.");
            }

            // Initialize the barcode generator with Code128 symbology and the desired text.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "ASPOSE"))
            {
                // Apply the validated rotation angle.
                generator.Parameters.RotationAngle = rotationAngle;

                // Build the full file path and save the barcode as a PNG image.
                string path = Path.Combine(folder, $"{fileName}.png");
                generator.Save(path, BarCodeImageFormat.Png);
            }
        }
    }
}