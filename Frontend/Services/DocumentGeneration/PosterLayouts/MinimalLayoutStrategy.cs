using Common.Models;
using QuestPDF.Fluent;

namespace Frontend.Services.DocumentGeneration.PosterLayouts
{
    public class MinimalLayoutStrategy : IPosterLayoutStrategy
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
                        .FontFamily("Times New Roman")
                        .FontColor("#000000")
                    );

                    // background should prob be image; we only have URL path
                    // i can't be arsed to make a url AND image validator
                    // as such, everyone gets the same color
                    page.Content().Background("#FFFFFF");

                    page.Content().Column(column => {
                        column.Item().PaddingTop(42).AlignLeft()
                            .Text(_event.Title)
                                .FontSize(34)
                                .Bold();

                        column.Item().PaddingTop(20).AlignLeft()
                            .Text(_event.Date.ToString("dd-MM-yyyy HH:mm"))
                                .FontSize(14);

                        column.Item().PaddingTop(6).AlignLeft()
                            .Text(_event.Venue)
                                .FontSize(14);

                        column.Item().PaddingTop(20).AlignLeft()
                            .Text(string.Concat("Ticket price: ", _event.TicketPrice.ToString("C")))
                                .FontSize(14);
                    });

                }))
                .GeneratePdf();
        }
    }
}
