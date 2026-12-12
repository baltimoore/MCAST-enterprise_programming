using Common.Models;
using QuestPDF.Fluent;

namespace Frontend.Services.DocumentGeneration.PosterLayouts
{
    public class ConferenceLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event _event)
        {
            // annoying we have to set this every time, but oh well
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            return Document
                .Create(container => container.Page(page =>
                {
                    page.Size(QuestPDF.Helpers.PageSizes.A4);
                    page.Margin(50);

                    page.DefaultTextStyle(style => style
                        .FontFamily("Open Sans")
                        .FontColor("#1495f5")
                    );

                    // background should prob be image; we only have URL path
                    // i can't be arsed to make a url AND image validator
                    // as such, everyone gets the same color
                    page.PageColor("#fffe4b");

                    page.Content().
                        AlignCenter().AlignMiddle()
                            .Text(_event.Title)
                                .FontSize(52)
                                .ExtraBold();
                }))
                .GeneratePdf();
        }
    }
}
