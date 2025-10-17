using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MyApp2.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GrapeCity.ActiveReports;
using GrapeCity.ActiveReports.SectionReportModel;
using GrapeCity.ActiveReports.Export.Pdf.Section;
using GrapeCity.ActiveReports.Document.Drawing;
using PdfSharpCore.Pdf;
using PdfSharpCore.Drawing;
 
namespace MyApp.Pages.Admin
{
    public class StatisticsModel : PageModel
    {
        private readonly Books2Context _context;
 
        public StatisticsModel(Books2Context context)
        {
            _context = context;
        }
 
        public List<CategoryStat> CategoryStats { get; set; }
        public List<AuthorStat> AuthorStats { get; set; }
        public List<LanguageStat> LanguageStats { get; set; }
        public List<PublisherStat> PublisherStats { get; set; }
        public int TotalBooks { get; set; }
        public int TotalAuthors { get; set; }
        public int TotalPublishers { get; set; }
        public async Task OnGetAsync()
        {
 
            LanguageStats = await _context.Books
    .GroupBy(b => b.Language)
    .Select(g => new LanguageStat
    {
        Language = g.Key,
        TotalBook = g.Count()
    })
    .OrderByDescending(x => x.TotalBook)
    .ToListAsync();
 
            PublisherStats = await _context.Books
                .GroupBy(b => b.Publisher.Publishername)
                .Select(g => new PublisherStat
                {
                    PublisherName = g.Key,
                    TotalBook = g.Count()
                })
                .OrderByDescending(x => x.TotalBook)
                .ToListAsync();
            CategoryStats = await _context.Categories
                .Select(c => new CategoryStat
                {
                    CategoryName = c.Categoryname,
                    TotalBook = c.Books.Count()
                })
                .OrderByDescending(x => x.TotalBook)
                .ToListAsync();
 
            AuthorStats = await _context.Authors
                .Select(a => new AuthorStat
                {
                    AuthorName = a.Authorname,
                    TotalBook = a.Books.Count()
                })
                .OrderByDescending(x => x.TotalBook)
                .ToListAsync();
            TotalBooks = await _context.Books.CountAsync();
            TotalAuthors = await _context.Authors.CountAsync();
            TotalPublishers = await _context.Publishers.CountAsync();
 
        }
 
        public async Task<IActionResult> OnPostExportCategoryPdfAsync()
        {
            await OnGetAsync();
 
            var doc = new PdfDocument();
            var page = doc.AddPage();
            page.Size = PdfSharpCore.PageSize.A4;
            var gfx = XGraphics.FromPdfPage(page);
 
            double margin = 40;
            double y = margin;
            double tableWidth = page.Width - 2 * margin;
 
            var titleFont = new XFont("Arial", 20, XFontStyle.Bold);
            var headerFont = new XFont("Arial", 13, XFontStyle.Bold);
            var normalFont = new XFont("Arial", 12, XFontStyle.Regular);
            var dateFont = new XFont("Arial", 10, XFontStyle.Italic);
 
            gfx.DrawString("Thống kê sách theo thể loại", titleFont, new XSolidBrush(XColor.FromArgb(78, 84, 200)), new XRect(margin, y, tableWidth, 30), XStringFormats.TopLeft);
            y += 35;
 
            gfx.DrawString($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}", dateFont, XBrushes.Black, new XRect(margin, y, tableWidth, 20), XStringFormats.TopLeft);
            y += 24;
 
            double rowHeight = 28;
            double col1Width = tableWidth * 0.7;
            double col2Width = tableWidth * 0.3;
            double tableTop = y;
 
            gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(143, 148, 251)), margin, y, tableWidth, rowHeight);
 
            gfx.DrawString("Thể loại", headerFont, XBrushes.White, new XRect(margin + 6, y + 5, col1Width, rowHeight), XStringFormats.TopLeft);
            gfx.DrawString("Số sách", headerFont, XBrushes.White, new XRect(margin + col1Width + 6, y + 5, col2Width, rowHeight), XStringFormats.TopLeft);
 
            y += rowHeight;
 
            int i = 0;
            foreach (var stat in CategoryStats)
            {
                var bgBrush = (i % 2 == 0) ? new XSolidBrush(XColor.FromArgb(230, 236, 255)) : XBrushes.White;
                gfx.DrawRectangle(bgBrush, margin, y, tableWidth, rowHeight);
 
                gfx.DrawString(stat.CategoryName, normalFont, new XSolidBrush(XColor.FromArgb(78, 84, 200)), new XRect(margin + 6, y + 5, col1Width, rowHeight), XStringFormats.TopLeft);
                gfx.DrawString(stat.TotalBook.ToString(), normalFont, XBrushes.Black, new XRect(margin + col1Width + 6, y + 5, col2Width, rowHeight), XStringFormats.TopLeft);
 
                y += rowHeight;
                i++;
            }
 
            gfx.DrawRectangle(new XPen(XColor.FromArgb(78, 84, 200), 1.5), margin, tableTop, tableWidth, y - tableTop);
 
            using var ms = new MemoryStream();
            doc.Save(ms, false);
            ms.Position = 0;
 
            return File(ms.ToArray(), "application/pdf", "ThongKeTheLoai.pdf");
        }
 
        public async Task<IActionResult> OnPostExportAuthorPdfAsync()
        {
            await OnGetAsync();
 
            var doc = new PdfDocument();
            var page = doc.AddPage();
            page.Size = PdfSharpCore.PageSize.A4;
            var gfx = XGraphics.FromPdfPage(page);
 
            double margin = 40;
            double y = margin;
            double tableWidth = page.Width - 2 * margin;
 
            var titleFont = new XFont("Arial", 20, XFontStyle.Bold);
            var headerFont = new XFont("Arial", 13, XFontStyle.Bold);
            var normalFont = new XFont("Arial", 12, XFontStyle.Regular);
            var dateFont = new XFont("Arial", 10, XFontStyle.Italic);
 
            gfx.DrawString("Thống kê sách theo tác giả", titleFont, new XSolidBrush(XColor.FromArgb(78, 84, 200)), new XRect(margin, y, tableWidth, 30), XStringFormats.TopLeft);
            y += 35;
 
            gfx.DrawString($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}", dateFont, XBrushes.Black, new XRect(margin, y, tableWidth, 20), XStringFormats.TopLeft);
            y += 24;
 
            double rowHeight = 28;
            double col1Width = tableWidth * 0.6;
            double col2Width = tableWidth * 0.4;
            double tableTop = y;
 
            gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(143, 148, 251)), margin, y, tableWidth, rowHeight);
 
            gfx.DrawString("Tác giả", headerFont, XBrushes.White, new XRect(margin + 6, y + 5, col1Width, rowHeight), XStringFormats.TopLeft);
            gfx.DrawString("Số sách", headerFont, XBrushes.White, new XRect(margin + col1Width + 6, y + 5, col2Width, rowHeight), XStringFormats.TopLeft);
 
            y += rowHeight;
 
            foreach (var stat in AuthorStats)
            {
                var bgBrush = stat.TotalBook % 2 == 0 ? new XSolidBrush(XColor.FromArgb(230, 236, 255)) : XBrushes.White;
                gfx.DrawRectangle(bgBrush, margin, y, tableWidth, rowHeight);
 
                gfx.DrawString(stat.AuthorName, normalFont, new XSolidBrush(XColor.FromArgb(78, 84, 200)), new XRect(margin + 6, y + 5, col1Width, rowHeight), XStringFormats.TopLeft);
                gfx.DrawString(stat.TotalBook.ToString(), normalFont, XBrushes.Black, new XRect(margin + col1Width + 6, y + 5, col2Width, rowHeight), XStringFormats.TopLeft);
 
                y += rowHeight;
            }
 
            gfx.DrawRectangle(new XPen(XColor.FromArgb(78, 84, 200), 1.5), margin, tableTop, tableWidth, y - tableTop);
 
            using var ms = new MemoryStream();
            doc.Save(ms, false);
            ms.Position = 0;
 
            return File(ms.ToArray(), "application/pdf", "ThongKeTacGia.pdf");
        }
 
        public async Task<IActionResult> OnPostExportLanguagePdfAsync()
        {
            await OnGetAsync();
 
            var doc = new PdfDocument();
            var page = doc.AddPage();
            page.Size = PdfSharpCore.PageSize.A4;
            var gfx = XGraphics.FromPdfPage(page);
 
            double margin = 40;
            double y = margin;
            double tableWidth = page.Width - 2 * margin;
 
            var titleFont = new XFont("Arial", 20, XFontStyle.Bold);
            var headerFont = new XFont("Arial", 13, XFontStyle.Bold);
            var normalFont = new XFont("Arial", 12, XFontStyle.Regular);
            var dateFont = new XFont("Arial", 10, XFontStyle.Italic);
 
            gfx.DrawString("Tỷ lệ sách theo ngôn ngữ", titleFont, new XSolidBrush(XColor.FromArgb(0, 172, 193)), new XRect(margin, y, tableWidth, 30), XStringFormats.TopLeft);
            y += 35;
 
            gfx.DrawString($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}", dateFont, XBrushes.Black, new XRect(margin, y, tableWidth, 20), XStringFormats.TopLeft);
            y += 24;
 
            double rowHeight = 28;
            double col1Width = tableWidth * 0.7;
            double col2Width = tableWidth * 0.3;
            double tableTop = y;
 
            gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(0, 172, 193)), margin, y, tableWidth, rowHeight);
            gfx.DrawString("Ngôn ngữ", headerFont, XBrushes.White, new XRect(margin + 6, y + 5, col1Width, rowHeight), XStringFormats.TopLeft);
            gfx.DrawString("Số sách", headerFont, XBrushes.White, new XRect(margin + col1Width + 6, y + 5, col2Width, rowHeight), XStringFormats.TopLeft);
            y += rowHeight;
 
            int i = 0;
            foreach (var stat in LanguageStats)
            {
                var bgBrush = (i % 2 == 0) ? new XSolidBrush(XColor.FromArgb(224, 247, 250)) : XBrushes.White;
                gfx.DrawRectangle(bgBrush, margin, y, tableWidth, rowHeight);
 
                gfx.DrawString(stat.Language, normalFont, new XSolidBrush(XColor.FromArgb(0, 172, 193)), new XRect(margin + 6, y + 5, col1Width, rowHeight), XStringFormats.TopLeft);
                gfx.DrawString(stat.TotalBook.ToString(), normalFont, XBrushes.Black, new XRect(margin + col1Width + 6, y + 5, col2Width, rowHeight), XStringFormats.TopLeft);
 
                y += rowHeight;
                i++;
            }
 
            gfx.DrawRectangle(new XPen(XColor.FromArgb(0, 172, 193), 1.5), margin, tableTop, tableWidth, y - tableTop);
 
            using var ms = new MemoryStream();
            doc.Save(ms, false);
            ms.Position = 0;
 
            return File(ms.ToArray(), "application/pdf", "ThongKeNgonNgu.pdf");
        }
 
public async Task<IActionResult> OnPostExportPublisherPdfAsync()
{
    await OnGetAsync();
 
    var doc = new PdfDocument();
    var page = doc.AddPage();
    page.Size = PdfSharpCore.PageSize.A4;
    var gfx = XGraphics.FromPdfPage(page);
 
    double margin = 40;
    double y = margin;
    double tableWidth = page.Width - 2 * margin;
 
    var titleFont = new XFont("Arial", 20, XFontStyle.Bold);
    var headerFont = new XFont("Arial", 13, XFontStyle.Bold);
    var normalFont = new XFont("Arial", 12, XFontStyle.Regular);
    var dateFont = new XFont("Arial", 10, XFontStyle.Italic);
 
    gfx.DrawString("Tỷ lệ sách theo nhà xuất bản", titleFont, new XSolidBrush(XColor.FromArgb(76, 175, 80)), new XRect(margin, y, tableWidth, 30), XStringFormats.TopLeft);
    y += 35;
 
    gfx.DrawString($"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}", dateFont, XBrushes.Black, new XRect(margin, y, tableWidth, 20), XStringFormats.TopLeft);
    y += 24;
 
    double rowHeight = 28;
    double col1Width = tableWidth * 0.7;
    double col2Width = tableWidth * 0.3;
    double tableTop = y;
 
    gfx.DrawRectangle(new XSolidBrush(XColor.FromArgb(76, 175, 80)), margin, y, tableWidth, rowHeight);
    gfx.DrawString("Nhà xuất bản", headerFont, XBrushes.White, new XRect(margin + 6, y + 5, col1Width, rowHeight), XStringFormats.TopLeft);
    gfx.DrawString("Số sách", headerFont, XBrushes.White, new XRect(margin + col1Width + 6, y + 5, col2Width, rowHeight), XStringFormats.TopLeft);
    y += rowHeight;
 
    int i = 0;
    foreach (var stat in PublisherStats)
    {
        var bgBrush = (i % 2 == 0) ? new XSolidBrush(XColor.FromArgb(232, 245, 233)) : XBrushes.White;
        gfx.DrawRectangle(bgBrush, margin, y, tableWidth, rowHeight);
 
        gfx.DrawString(stat.PublisherName, normalFont, new XSolidBrush(XColor.FromArgb(76, 175, 80)), new XRect(margin + 6, y + 5, col1Width, rowHeight), XStringFormats.TopLeft);
        gfx.DrawString(stat.TotalBook.ToString(), normalFont, XBrushes.Black, new XRect(margin + col1Width + 6, y + 5, col2Width, rowHeight), XStringFormats.TopLeft);
 
        y += rowHeight;
        i++;
    }
 
    gfx.DrawRectangle(new XPen(XColor.FromArgb(76, 175, 80), 1.5), margin, tableTop, tableWidth, y - tableTop);
 
    using var ms = new MemoryStream();
    doc.Save(ms, false);
    ms.Position = 0;
 
    return File(ms.ToArray(), "application/pdf", "ThongKeNhaXuatBan.pdf");
}
 
 
    }
 
    public class CategoryStat
    {
        public required string CategoryName { get; set; }
        public int TotalBook { get; set; }
    }
 
    public class AuthorStat
    {
        public required string AuthorName { get; set; }
        public int TotalBook { get; set; }
    }
    public class LanguageStat
{
    public required string Language { get; set; }
    public int TotalBook { get; set; }
}
public class PublisherStat
{
    public required string PublisherName { get; set; }
    public int TotalBook { get; set; }
}
}