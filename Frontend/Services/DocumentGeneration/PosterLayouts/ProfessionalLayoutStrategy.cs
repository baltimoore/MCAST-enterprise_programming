using Common.Models;
using QuestPDF.Fluent;

namespace Frontend.Services.DocumentGeneration.PosterLayouts
{
    public class ProfessionalLayoutStrategy : IPosterLayoutStrategy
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
                        .FontColor("#263238"));

                    // background should prob be image; we only have URL path
                    // i can't be arsed to make a url AND image validator
                    // as such, everyone gets the same color
                    page.PageColor("#AAEEEE");

                    page.Header().AlignRight().Element(c => {
                        c
                            .Background("#133b3b")
                            .CornerRadius(20)
                            .PaddingHorizontal(10).PaddingVertical(4)
                            .Text(_event.Category)
                            .FontSize(9)
                            .Bold()
                            .FontColor("#ffffff");
                    });

                    page.Content().Column(column => {
                        column.Item().PaddingVertical(36).AlignCenter()
                            .Text(_event.Title)
                                .FontSize(48)
                                .Bold()
                                .FontColor("#183B4E")
                                .AlignCenter();

                        column.Item().PaddingVertical(18).AlignCenter()
                            .Text(_event.Description)
                                .FontSize(14)
                                .FontColor("#52646D");

                        column.Item().AlignCenter()
                            .Text(_event.Date.ToString("dddd, MMMM d, yyyy"))
                                .FontSize(24)
                                .FontColor("#183B4E");

                        column.Item().PaddingTop(6).AlignCenter()
                            .Text(_event.Venue)
                                .FontSize(24)
                                .FontColor("#183B4E");

                        // empty spacer to keep ticket price near bottom
                        column.Item().Height(250);

                        column.Item()
                            .AlignCenter()
                            .Background("#F2F5F6")
                            .PaddingVertical(18)
                            .PaddingHorizontal(28)
                            .Column(price => {
                                price.Item().AlignCenter().Text("TICKET PRICE")
                                    .FontSize(9)
                                    .Bold()
                                    .LetterSpacing(1)
                                    .FontColor("#71818A");

                                price.Item().PaddingTop(5).AlignCenter().Text(_event.TicketPrice.ToString("C"))
                                    .FontSize(25)
                                    .Bold()
                                    .FontColor("#183B4E");
                        });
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
