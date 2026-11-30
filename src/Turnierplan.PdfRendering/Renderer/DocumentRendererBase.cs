using System.Diagnostics;
using QuestPDF.Fluent;
using Turnierplan.Core.Tournament;
using Turnierplan.Localization;
using Turnierplan.PdfRendering.Configuration;
using Turnierplan.PdfRendering.Tracing;

namespace Turnierplan.PdfRendering.Renderer;

public abstract class DocumentRendererBase : IDocumentRenderer
{
    protected static readonly string[] DefaultFontFamilies = ["Lato", "Noto Emoji"];

    private protected DocumentRendererBase()
    {
    }

    public abstract Type DocumentConfigurationType { get; }

    public abstract void Render(Tournament tournament, IDocumentConfiguration configuration, ILocalization localization, Stream destination);
}

public abstract class DocumentRendererBase<T> : DocumentRendererBase
    where T : IDocumentConfiguration
{
    private readonly Lock _lock = new();
    private bool _renderCalled;

    public override Type DocumentConfigurationType => typeof(T);

    protected Activity? CurrentActivity { get; private set; }

    public override void Render(Tournament tournament, IDocumentConfiguration configuration, ILocalization localization, Stream destination)
    {
        lock (_lock)
        {
            if (_renderCalled)
            {
                throw new InvalidOperationException("Each instance of document renderer can only be used once.");
            }

            _renderCalled = true;
        }

        if (configuration is not T documentConfiguration)
        {
            throw new InvalidOperationException($"Expected document configuration of type '{typeof(T).Name}', but got {configuration.GetType().FullName}");
        }

        CurrentActivity = DocumentRendererActivitySource.RenderPdfDocument(GetType());

        try
        {
            var document = Render(tournament, documentConfiguration, localization);

            document.GeneratePdf(destination);

            CurrentActivity?.SetTag("turnierplan.renderer.output_size", destination.Position);
            CurrentActivity?.Stop();
        }
        catch (Exception ex)
        {
            CurrentActivity?.AddException(ex);
            CurrentActivity?.Stop();

            throw;
        }
        finally
        {
            try
            {
                CurrentActivity?.Dispose();
            }
            catch
            {
                // Ignored
            }
        }
    }

    protected abstract Document Render(Tournament tournament, T configuration, ILocalization localization);
}
