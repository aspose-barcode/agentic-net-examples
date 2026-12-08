// Title: Dependency Injection for Aspose.BarCode Generator in ASP.NET Core
// Description: Demonstrates how to register and resolve a barcode generator provider using Microsoft.Extensions.DependencyInjection, then generate and save a barcode image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of the BarcodeGenerator class together with ASP.NET Core's built‑in dependency injection. Developers often need to inject barcode services into controllers or other components to create barcodes on demand, configure symbology, and output images in various formats. The pattern shown here is common for decoupling barcode creation logic from consuming code.
// Prompt: Provide sample code that uses dependency injection to supply barcode generator instances in ASP.NET Core.
// Tags: barcode symbology, generation, dependency injection, aspnet core, aspose.barcode, png, code128

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;
using Microsoft.Extensions.DependencyInjection;

namespace BarcodeDiSample
{
    /// <summary>
    /// Provides a contract for creating <see cref="BarcodeGenerator"/> instances with a specific code text.
    /// </summary>
    public interface IBarcodeGeneratorProvider
    {
        /// <summary>
        /// Creates a new <see cref="BarcodeGenerator"/> configured with the supplied code text.
        /// </summary>
        /// <param name="codeText">The text to encode in the barcode.</param>
        /// <returns>A configured <see cref="BarcodeGenerator"/> instance.</returns>
        BarcodeGenerator Create(string codeText);
    }

    /// <summary>
    /// Implementation of <see cref="IBarcodeGeneratorProvider"/> that uses a predefined <see cref="BaseEncodeType"/>.
    /// </summary>
    public class BarcodeGeneratorProvider : IBarcodeGeneratorProvider
    {
        private readonly BaseEncodeType _encodeType;

        /// <summary>
        /// Initializes a new instance with the specified barcode symbology.
        /// </summary>
        /// <param name="encodeType">The barcode symbology to use (e.g., Code128).</param>
        public BarcodeGeneratorProvider(BaseEncodeType encodeType)
        {
            _encodeType = encodeType ?? throw new ArgumentNullException(nameof(encodeType));
        }

        /// <inheritdoc/>
        public BarcodeGenerator Create(string codeText)
        {
            if (string.IsNullOrEmpty(codeText))
                throw new ArgumentException("Code text must be provided.", nameof(codeText));

            // Create a new generator instance with the configured symbology.
            var generator = new BarcodeGenerator(_encodeType, codeText);

            // Example of additional configuration: set X-dimension and bar fill mode.
            generator.Parameters.Barcode.XDimension.Point = 2f;
            generator.Parameters.Barcode.FilledBars = false;

            return generator;
        }
    }

    /// <summary>
    /// Sample program showing DI registration of a barcode generator provider and usage.
    /// </summary>
    class Program
    {
        /// <summary>
        /// Entry point that builds the service provider, creates a barcode, and saves it as PNG.
        /// </summary>
        static void Main()
        {
            // Set up a simple DI container.
            var services = new ServiceCollection();

            // Register the desired barcode symbology (Code128) as a singleton.
            services.AddSingleton<BaseEncodeType>(EncodeTypes.Code128);

            // Register the provider that creates BarcodeGenerator instances.
            services.AddTransient<IBarcodeGeneratorProvider, BarcodeGeneratorProvider>();

            // Build the service provider.
            using (ServiceProvider serviceProvider = services.BuildServiceProvider())
            {
                // Resolve the provider from the container.
                var generatorProvider = serviceProvider.GetRequiredService<IBarcodeGeneratorProvider>();

                // Create a barcode generator for sample text.
                using (BarcodeGenerator generator = generatorProvider.Create("Sample123"))
                {
                    // Define the output path for the PNG image.
                    string outputPath = Path.Combine(Path.GetTempPath(), "barcode_di_sample.png");

                    // Save the barcode image to the specified file.
                    generator.Save(outputPath, BarCodeImageFormat.Png);

                    Console.WriteLine($"Barcode image saved to: {outputPath}");
                }
            }
        }
    }
}