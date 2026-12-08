// Title: Register Font from Stream and Generate Code128 Barcode
// Description: Demonstrates how to register a TrueType font from a file stream, generate a Code128 barcode using default styling, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode font management and barcode generation category. It shows usage of Aspose.BarCode.Generation.BarcodeGenerator, FontMode.Manual, and the .NET Standard/Core font backend via Aspose.Drawing.Text.PrivateFontCollection. Developers often need to embed custom fonts for barcode text rendering, especially when deploying to environments without installed fonts. The snippet illustrates registering fonts from streams and creating barcodes with default appearance.
// Prompt: Register a font from a stream, generate barcode with default style, and save as "code128_default_stream.png". Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: barcode, code128, font registration, stream, png, aspose.barcode, manual font mode, .net core

using System;
using System.IO;
using System.Runtime.InteropServices;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Text;

namespace AsposeBarcodeExample
{
    /// <summary>
    /// Demonstrates registering a custom font from a stream and generating a Code128 barcode image.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point of the example. Registers a font, creates a barcode, and saves it as a PNG file.
        /// </summary>
        static void Main()
        {
            // Path to the TrueType font file to be registered (adjust the path as needed)
            string fontPath = "samplefont.ttf";

            // Verify that the font file exists before attempting registration
            if (File.Exists(fontPath))
            {
                // Open the font file as a read‑only stream and register it with the Aspose font loader
                using (FileStream fontStream = new FileStream(fontPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    AsposeFontsLoader.RegisterFontFromStream(fontStream);
                }
            }
            else
            {
                // Inform the user that the custom font could not be found; the barcode will use default fonts
                Console.WriteLine($"Font file \"{fontPath}\" not found. Continuing without custom font registration.");
            }

            // Create a barcode generator for Code128 symbology with sample data
            using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "1234567890"))
            {
                // Set the font mode to Manual so that the generator uses fonts from the registered collection
                generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;

                // Save the generated barcode as a PNG image with the specified file name
                generator.Save("code128_default_stream.png", BarCodeImageFormat.Png);
            }

            // Output a confirmation message indicating successful generation
            Console.WriteLine("Barcode generated: code128_default_stream.png");
        }
    }

    /// <summary>
    /// Helper class for loading TrueType fonts from streams into the Aspose.Drawing font collections.
    /// </summary>
    public static class AsposeFontsLoader
    {
        /// <summary>
        /// Registers a font contained in the provided stream with the installed font collection.
        /// </summary>
        /// <param name="fontStream">Stream containing the font data.</param>
        public static void RegisterFontFromStream(Stream fontStream)
        {
            // Load the font into a private collection to avoid affecting the system fonts directly
            PrivateFontCollection privateCollection = new PrivateFontCollection();
            AddFontData(privateCollection, fontStream);

            // Merge the private collection into the installed fonts so Aspose can locate it
            InstalledFontCollection installed = new InstalledFontCollection();
            installed.AddFamilies(privateCollection.Families);
        }

        /// <summary>
        /// Reads font data from the stream and adds it to the specified private font collection.
        /// </summary>
        /// <param name="privateCollection">The private font collection to populate.</param>
        /// <param name="fontStream">Stream containing the font bytes.</param>
        private static void AddFontData(PrivateFontCollection privateCollection, Stream fontStream)
        {
            // Allocate a byte array to hold the entire font file
            byte[] fontData = new byte[fontStream.Length];
            fontStream.Position = 0;
            fontStream.Read(fontData, 0, fontData.Length);

            // Allocate unmanaged memory and copy the font data for registration
            IntPtr dataPointer = Marshal.AllocHGlobal(fontData.Length);
            try
            {
                Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
                privateCollection.AddMemoryFont(dataPointer, fontData.Length);
            }
            finally
            {
                // Ensure the unmanaged memory is released even if an exception occurs
                Marshal.FreeHGlobal(dataPointer);
            }
        }
    }
}