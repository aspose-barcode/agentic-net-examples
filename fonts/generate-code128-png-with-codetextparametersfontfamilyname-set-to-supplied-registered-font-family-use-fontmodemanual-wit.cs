// Title: Generate Code128 Barcode PNG with Custom Font via Aspose.BarCode
// Description: Demonstrates creating a Code128 barcode image in PNG format while applying a manually specified font family loaded from a TrueType file.
// Category-Description: This example belongs to the Aspose.BarCode .NET barcode generation category, illustrating how to register custom fonts and configure CodeTextParameters for manual font rendering. It uses BarcodeGenerator, EncodeTypes, FontMode, and Aspose.Drawing font collections. Developers often need to embed brand‑specific fonts in barcodes for compliance or branding, and this snippet shows the typical steps for loading a font, setting FontMode.Manual, and saving the barcode image.
// Prompt: Generate a Code128 PNG with CodeTextParameters.Font.FamilyName set to a supplied registered font family. Use FontMode.Manual with the documented .NET Standard/Core font backend.
// Tags: code128, barcode, png, custom font, manual fontmode, aspose.barcode, .net, font registration

using System;
using System.IO;
using System.Runtime.InteropServices;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Text;

namespace Code128Generator
{
    /// <summary>
    /// Provides helper methods to load and register TrueType fonts from files or streams
    /// so that they can be used by Aspose.BarCode's manual font rendering mode.
    /// </summary>
    public class AsposeFontsLoader
    {
        /// <summary>
        /// Registers a font from a file path. The file must be a valid TrueType or OpenType font.
        /// </summary>
        /// <param name="fontName">Full path to the font file.</param>
        public static void RegisterFontFromFile(string fontName)
        {
            // Open the font file as a read‑only stream and forward it to the stream‑based registration method.
            using (Stream fontStream = new FileStream(fontName, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                RegisterFontFromStream(fontStream);
            }
        }

        /// <summary>
        /// Registers a font from a <see cref="Stream"/> containing the font data.
        /// </summary>
        /// <param name="fontStream">Stream that holds the font bytes.</param>
        public static void RegisterFontFromStream(Stream fontStream)
        {
            // Create a private collection to hold the font temporarily.
            PrivateFontCollection collection = new PrivateFontCollection();
            AddFontData(collection, fontStream);

            // Merge the private collection into the installed collection so Aspose can locate it.
            InstalledFontCollection installed = new InstalledFontCollection();
            installed.AddFamilies(collection.Families);
        }

        /// <summary>
        /// Reads the font bytes from the provided stream and adds them to the given <see cref="PrivateFontCollection"/>.
        /// </summary>
        /// <param name="privateCollection">The collection to which the font will be added.</param>
        /// <param name="fontStream">Stream containing the raw font data.</param>
        public static void AddFontData(PrivateFontCollection privateCollection, Stream fontStream)
        {
            // Allocate a byte array sized to the stream length and read the entire font.
            byte[] fontData = new byte[fontStream.Length];
            fontStream.Position = 0;
            fontStream.Read(fontData, 0, fontData.Length);

            // Allocate unmanaged memory, copy the font data, and register it with the collection.
            IntPtr dataPointer = Marshal.AllocHGlobal(fontData.Length);
            try
            {
                Marshal.Copy(fontData, 0, dataPointer, fontData.Length);
                privateCollection.AddMemoryFont(dataPointer, fontData.Length);
            }
            finally
            {
                // Ensure the unmanaged memory is released even if an exception occurs.
                Marshal.FreeHGlobal(dataPointer);
            }
        }
    }

    class Program
    {
        /// <summary>
        /// Entry point of the example. Generates a Code128 barcode PNG using a custom font
        /// registered at runtime and configured via <c>FontMode.Manual</c>.
        /// </summary>
        /// <param name="args">
        /// Optional command‑line arguments:
        /// <list type="bullet">
        /// <item><description>args[0] – Path to the TrueType font file.</description></item>
        /// <item><description>args[1] – Font family name as registered in the font file.</description></item>
        /// </list>
        /// </param>
        static void Main(string[] args)
        {
            // Determine font file path and family name from arguments or use defaults.
            string fontPath = args.Length > 0 ? args[0] : "fonts/CustomFont.ttf";
            string fontFamily = args.Length > 1 ? args[1] : "CustomFont";

            // Verify that the font file exists before attempting registration.
            if (!File.Exists(fontPath))
            {
                Console.WriteLine($"Font file not found: {fontPath}");
                Console.WriteLine("Proceeding without custom font registration.");
            }
            else
            {
                // Register the custom font so it becomes available to Aspose.BarCode.
                AsposeFontsLoader.RegisterFontFromFile(fontPath);
                Console.WriteLine($"Registered font from: {fontPath}");
            }

            // Define output image path and the text to encode in the barcode.
            string outputPath = "code128.png";
            string codeText = "Aspose.BarCode";

            // Create a BarcodeGenerator for Code128 with the specified code text.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                // Switch to manual font mode and assign the custom font family.
                generator.Parameters.Barcode.CodeTextParameters.FontMode = FontMode.Manual;
                generator.Parameters.Barcode.CodeTextParameters.Font.FamilyName = fontFamily;

                // Optionally set the font size (points).
                generator.Parameters.Barcode.CodeTextParameters.Font.Size.Point = 12f;

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
        }
    }
}