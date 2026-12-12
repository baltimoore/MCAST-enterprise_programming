using Common.Models;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Frontend.Services.DocumentGeneration.PosterLayouts
{
    public class ConferenceLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            return Document
                .Create(document => document.Page(page =>
                {
                    page.Size(QuestPDF.Helpers.PageSizes.A4);
                    page.Margin(38);

                    page.DefaultTextStyle(style => style
                        .FontFamily("Open Sans")
                        .FontColor("#20343A"));

                    page.PageColor("#FFF8EA");

                    page.Header()
                        .PaddingBottom(18)
                        .Row(row =>
                        {
                            row.RelativeItem()
                                .AlignMiddle()
                                .Text("EVENT")
                                .FontSize(10)
                                .Bold()
                                .LetterSpacing(2)
                                .FontColor("#E4572E");

                            row.AutoItem()
                                .Background("#20343A")
                                .CornerRadius(14)
                                .PaddingHorizontal(14)
                                .PaddingVertical(7)
                                .Text(eventItem.Category)
                                .FontSize(10)
                                .Bold()
                                .FontColor("#FFFFFF");
                        });

                    page.Content().Column(column =>
                    {
                        column.Spacing(18);

                        column.Item()
                            .Height(8)
                            .Background("#F3A712")
                            .CornerRadius(4);

                        column.Item()
                            .PaddingTop(14)
                            .AlignCenter()
                            .Text(eventItem.Title)
                            .FontSize(42)
                            .Bold()
                            .FontColor("#20343A")
                            .AlignCenter();

                        column.Item()
                            .AlignCenter()
                            .MaxWidth(430)
                            .Text(eventItem.Description)
                            .FontSize(14)
                            .LineHeight(1.35f)
                            .FontColor("#52666B")
                            .AlignCenter();

                        column.Item()
                            .PaddingTop(8)
                            .Background("#E9F3E8")
                            .CornerRadius(16)
                            .PaddingVertical(16)
                            .PaddingHorizontal(20)
                            .Column(details =>
                            {
                                details.Spacing(8);

                                details.Item()
                                    .AlignCenter()
                                    .Text(eventItem.Date.ToString("dddd, MMMM d, yyyy"))
                                    .FontSize(19)
                                    .Bold()
                                    .FontColor("#20343A");

                                details.Item()
                                    .AlignCenter()
                                    .Text(eventItem.Venue)
                                    .FontSize(17)
                                    .FontColor("#3D6460");
                            });

                        column.Item()
                            .PaddingTop(8)
                            .AlignCenter()
                            .Background("#FFFFFF")
                            .Border(1, "#F3D9B8")
                            .CornerRadius(18)
                            .PaddingVertical(16)
                            .PaddingHorizontal(32)
                            .Column(price =>
                            {
                                price.Item()
                                    .AlignCenter()
                                    .Text("TICKET PRICE")
                                    .FontSize(10)
                                    .Bold()
                                    .LetterSpacing(1.5f)
                                    .FontColor("#E4572E");

                                price.Item()
                                    .PaddingTop(4)
                                    .AlignCenter()
                                    .Text(eventItem.TicketPrice.ToString("C"))
                                    .FontSize(28)
                                    .Bold()
                                    .FontColor("#20343A");
                            });
                    });

                    page.Footer()
                        .PaddingTop(14)
                        .AlignCenter()
                        .Text(eventItem.Organizer)
                        .FontSize(10)
                        .FontColor("#52666B");
                }))
                .GeneratePdf();
        }
    }
}
