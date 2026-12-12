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
                        .FontFamily("DejaVu Serif")
                        .FontColor("#000000")
                        .FontSize(14)
                    );

                    // background should prob be image; we only have URL path
                    // i can't be arsed to make a url AND image validator
                    // as such, everyone gets the same color
                    page.PageColor("#FFFFFF");

                    page.Header().AlignRight().Element(c => {
                        c
                            .Background("#000000")
                            .CornerRadius(20)
                            .PaddingHorizontal(10).PaddingVertical(4)
                            .Text(_event.Category)
                            .FontSize(9)
                            .Bold()
                            .FontColor("#ffffff");
                    });

                    page.Content().Column(column => {
                        column.Item().PaddingBottom(30)
                            .Text(_event.Title)
                                .FontSize(34)
                                .Bold();

                        column.Item().PaddingVertical(6).AlignLeft()
                            .Text(string.Concat(
                                _event.Venue, ", ",
                                _event.Date.ToString("dd-MM-yyyy HH:mm")
                            ));

                        column.Item().AlignLeft()
                            .Text(string.Concat("Ticket price: ", _event.TicketPrice.ToString("C")))
                                .FontSize(14);

                        column.Item().PaddingVertical(30).AlignLeft()
                            .Text(_event.Description);

                    });

                    page.Footer().AlignCenter().Element(c => {
                        c
                            .Text(_event.Organizer)
                            .FontSize(9);
                    });

                }))
                .GeneratePdf();
        }
    }
}
