using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using FossTech.Areas.FossTech.ViewModels;
using FossTech.Data;
using FossTech.Helpers;
using FossTech.Models;
using FossTech.Props;

namespace FossTech.Areas.FossTech.Controllers
{
    [Area("FossTech")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class FontsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IWritableOptions<WebsiteSettings> _writableLocations;

        public FontsController(
            ApplicationDbContext context,
            IWebHostEnvironment env,
            IConfiguration configuration,
            IWritableOptions<WebsiteSettings> writableLocations)
        {
            _context = context;
            _env = env;
            _configuration = configuration;
            _writableLocations = writableLocations;
        }

        public async Task<IActionResult> Index()
        {
            var webSetting = await _context.WebSettings.FirstOrDefaultAsync();
            var section = _configuration.GetSection("WebsiteSettings");

            var availableFonts = await _context.SiteFonts.OrderBy(f => f.IsCustom).ThenBy(f => f.Name).ToListAsync();
            if (!availableFonts.Any())
            {
                // Fallback default list if DB hasn't populated yet
                var defaultNames = new[] { "Montserrat", "Playfair Display", "Poppins", "Outfit", "Oswald", "Inter", "Roboto", "Open Sans", "Lato", "Raleway", "Cinzel", "Bebas Neue" };
                foreach (var name in defaultNames)
                {
                    _context.SiteFonts.Add(new SiteFont { Name = name, IsCustom = false });
                }
                await _context.SaveChangesAsync();
                availableFonts = await _context.SiteFonts.OrderBy(f => f.IsCustom).ThenBy(f => f.Name).ToListAsync();
            }

            var fonts = new Fonts
            {
                BodyFont = webSetting?.BodyFont ?? section.GetValue<string>("BodyFont") ?? section.GetValue<string>("PrimaryFont") ?? "Montserrat",
                HeadingFont = webSetting?.HeadingFont ?? section.GetValue<string>("HeadingFont") ?? "Montserrat",
                NavFont = webSetting?.NavFont ?? section.GetValue<string>("NavFont") ?? "Montserrat",
                ButtonFont = webSetting?.ButtonFont ?? section.GetValue<string>("ButtonFont") ?? "Montserrat",
                FooterFont = webSetting?.FooterFont ?? section.GetValue<string>("FooterFont") ?? "Montserrat",
                CustomFontName = webSetting?.CustomFontName ?? section.GetValue<string>("CustomFontName") ?? "",
                AvailableFonts = availableFonts
            };

            return View(fonts);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Fonts model)
        {
            if (ModelState.IsValid)
            {
                var webSetting = await _context.WebSettings.FirstOrDefaultAsync();
                if (webSetting == null)
                {
                    webSetting = new WebSetting();
                    _context.WebSettings.Add(webSetting);
                }

                webSetting.BodyFont = model.BodyFont;
                webSetting.HeadingFont = model.HeadingFont;
                webSetting.NavFont = model.NavFont;
                webSetting.ButtonFont = model.ButtonFont;
                webSetting.FooterFont = model.FooterFont;
                webSetting.CustomFontName = model.CustomFontName?.Trim() ?? "";

                await _context.SaveChangesAsync();

                // Also update appsettings.json via writable locations for configuration fallback
                _writableLocations.Update(opt =>
                {
                    opt.BodyFont = model.BodyFont;
                    opt.PrimaryFont = model.BodyFont;
                    opt.HeadingFont = model.HeadingFont;
                    opt.NavFont = model.NavFont;
                    opt.ButtonFont = model.ButtonFont;
                    opt.FooterFont = model.FooterFont;
                    opt.CustomFontName = model.CustomFontName?.Trim() ?? "";
                });

                TempData["_alert.type"] = "success";
                TempData["_alert.title"] = "Font typography updated successfully from database!";
                return RedirectToAction(nameof(Index));
            }

            model.AvailableFonts = await _context.SiteFonts.OrderBy(f => f.IsCustom).ThenBy(f => f.Name).ToListAsync();
            return View("Index", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddCustomFont(string fontName)
        {
            if (string.IsNullOrWhiteSpace(fontName))
            {
                TempData["_alert.type"] = "danger";
                TempData["_alert.title"] = "Please enter a valid Google Font family name!";
                return RedirectToAction(nameof(Index));
            }

            var cleanName = fontName.Trim();
            var exists = await _context.SiteFonts.AnyAsync(f => f.Name.ToLower() == cleanName.ToLower());
            if (!exists)
            {
                _context.SiteFonts.Add(new SiteFont
                {
                    Name = cleanName,
                    IsCustom = true,
                    CreatedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();

                TempData["_alert.type"] = "success";
                TempData["_alert.title"] = $"Font '{cleanName}' added successfully to Database!";
            }
            else
            {
                TempData["_alert.type"] = "info";
                TempData["_alert.title"] = $"Font '{cleanName}' already exists in Database.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFont(int id)
        {
            var font = await _context.SiteFonts.FindAsync(id);
            if (font != null)
            {
                var fontName = font.Name;
                _context.SiteFonts.Remove(font);

                // Revert any component selections using this deleted font back to default 'Montserrat'
                var webSetting = await _context.WebSettings.FirstOrDefaultAsync();
                if (webSetting != null)
                {
                    if (string.Equals(webSetting.HeadingFont, fontName, StringComparison.OrdinalIgnoreCase)) webSetting.HeadingFont = "Montserrat";
                    if (string.Equals(webSetting.NavFont, fontName, StringComparison.OrdinalIgnoreCase)) webSetting.NavFont = "Montserrat";
                    if (string.Equals(webSetting.ButtonFont, fontName, StringComparison.OrdinalIgnoreCase)) webSetting.ButtonFont = "Montserrat";
                    if (string.Equals(webSetting.FooterFont, fontName, StringComparison.OrdinalIgnoreCase)) webSetting.FooterFont = "Montserrat";
                    if (string.Equals(webSetting.BodyFont, fontName, StringComparison.OrdinalIgnoreCase)) webSetting.BodyFont = "Montserrat";
                }

                await _context.SaveChangesAsync();

                TempData["_alert.type"] = "success";
                TempData["_alert.title"] = $"Font '{fontName}' removed successfully from Database!";
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Reset()
        {
            var webSetting = await _context.WebSettings.FirstOrDefaultAsync();
            if (webSetting != null)
            {
                webSetting.BodyFont = "Montserrat";
                webSetting.HeadingFont = "Montserrat";
                webSetting.NavFont = "Montserrat";
                webSetting.ButtonFont = "Montserrat";
                webSetting.FooterFont = "Montserrat";
                webSetting.CustomFontName = "";
                await _context.SaveChangesAsync();
            }

            _writableLocations.Update(opt =>
            {
                opt.BodyFont = "Montserrat";
                opt.PrimaryFont = "Montserrat";
                opt.HeadingFont = "Montserrat";
                opt.NavFont = "Montserrat";
                opt.ButtonFont = "Montserrat";
                opt.FooterFont = "Montserrat";
                opt.CustomFontName = "";
            });

            TempData["_alert.type"] = "info";
            TempData["_alert.title"] = "Font typography reset to default!";
            return RedirectToAction(nameof(Index));
        }
    }
}
