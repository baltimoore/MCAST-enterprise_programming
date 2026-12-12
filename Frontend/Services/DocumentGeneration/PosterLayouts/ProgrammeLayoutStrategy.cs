using Common.Models;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;

namespace Frontend.Services.DocumentGeneration.PosterLayouts
{
    public class ProgrammeLayoutStrategy : IPosterLayoutStrategy
    {
        public byte[] GeneratePoster(Event eventItem)
        {
            // annoying we have to set this every time, but oh well
            QuestPDF.Settings.License = LicenseType.Community;

            return Document
                .Create(container => container.Page(page => {
                    page.Size(QuestPDF.Helpers.PageSizes.A4);
                    page.Margin(50);

                    page.DefaultTextStyle(style => style
                        .FontFamily("Times New Roman")
                        .FontColor("#000000")
                    );

                    page.Content().Background("#FFFFFF");

                    page.Header().Row(row => {
                        row.AutoItem().AlignCenter()
                            .Text(eventItem.Title)
                                .FontSize(34)
                                .Bold();
                    });

                    page.Content().Element(container => {
                        ComposeTimetables(container, eventItem.Sessions);
                    });
                }))
                .GeneratePdf(); ;
        }

        void ComposeTimetables(IContainer container, ICollection<Session> sessions)
        {
            var sessionsByDate = sessions
                .OrderBy(session => session.StartTime)
                .GroupBy(session => session.StartTime.Date)
                .OrderBy(group => group.Key);

            container.Column(c => {
                c.Spacing(16);

                foreach (var group in sessionsByDate)
                {
                    c.Item()
                        .Text(group.Key.ToString("dddd, dd. MMMM yyyy"))
                        .FontSize(18)
                        .Bold();

                    c.Item().Element(tableContainer =>
                        ComposeSessionTable(tableContainer, group));
                }
            });
        }


        void ComposeSessionTable(IContainer container, IEnumerable<Session> sessions)
        {
            container.Table(table =>
            {
                // every table requires a list of columns and their widths
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(50);
                    columns.ConstantColumn(50);
                    columns.RelativeColumn();
                    columns.ConstantColumn(100);
                });

                // if the table spans multiple pages,
                // its header and footer are repeated on every page
                table.Header(header =>
                {
                    header.Cell().Element(HeaderCellStyle).Text("Start time");
                    header.Cell().Element(HeaderCellStyle).Text("End time");
                    header.Cell().Element(HeaderCellStyle).Text("Session");
                    header.Cell().Element(HeaderCellStyle).Text("Location");
                });

                foreach (Session s in sessions)
                {
                    table.Cell().Element(CellStyle)
                        .Text(s.StartTime.ToString("HH:mm"));
                    table.Cell().Element(CellStyle)
                        .Text(s.EndTime.ToString("HH:mm"));
                    table.Cell().Element(CellStyle).Column(c => {
                        c.Item()
                            .Text(s.Title);
                        c.Item()
                            .Text(s.Speaker)
                                .Italic();
                    });
                    table.Cell().Element(CellStyle)
                        .Text(s.Room);
                }
            });

            // use a method to reuse a style across cells;
            // it returns the container, so the chain continues
            static IContainer HeaderCellStyle(IContainer container) => container
                .DefaultTextStyle(x => x.Bold())
                .BorderBottom(1)
                .PaddingVertical(5);

            static IContainer CellStyle(IContainer container) => container
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten2)
                .PaddingVertical(5);
        }
    }
}
