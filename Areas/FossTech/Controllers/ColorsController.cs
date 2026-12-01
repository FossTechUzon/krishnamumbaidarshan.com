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
    public class ColorsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IWritableOptions<WebsiteSettings> _writableLocations;

        public ColorsController(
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
            var colors = new Colors
            {
                PrimaryColor = !string.IsNullOrWhiteSpace(webSetting?.PrimaryColor) ? webSetting.PrimaryColor : (section.GetValue<string>("PrimaryColor") ?? "#f7971e"),
                HeaderBgColor = !string.IsNullOrWhiteSpace(webSetting?.HeaderBgColor) ? webSetting.HeaderBgColor : (section.GetValue<string>("HeaderBgColor") ?? "#09425A"),
                HeaderTextColor = !string.IsNullOrWhiteSpace(webSetting?.HeaderTextColor) ? webSetting.HeaderTextColor : (section.GetValue<string>("HeaderTextColor") ?? "#ffffff"),
                HeaderHoverColor = !string.IsNullOrWhiteSpace(webSetting?.HeaderHoverColor) ? webSetting.HeaderHoverColor : (section.GetValue<string>("HeaderHoverColor") ?? "#ffbd30"),
                MobileNavColor = !string.IsNullOrWhiteSpace(webSetting?.MobileNavColor) ? webSetting.MobileNavColor : (section.GetValue<string>("MobileNavColor") ?? "#ffffff"),
                PageBgColor = !string.IsNullOrWhiteSpace(webSetting?.PageBgColor) ? webSetting.PageBgColor : (section.GetValue<string>("PageBgColor") ?? "#ffffff"),
                PageTextColor = !string.IsNullOrWhiteSpace(webSetting?.PageTextColor) ? webSetting.PageTextColor : (section.GetValue<string>("PageTextColor") ?? "#333333"),
                FooterBgColor = !string.IsNullOrWhiteSpace(webSetting?.FooterBgColor) ? webSetting.FooterBgColor : (section.GetValue<string>("FooterBgColor") ?? "#0f1f2e"),
                FooterTextColor = !string.IsNullOrWhiteSpace(webSetting?.FooterTextColor) ? webSetting.FooterTextColor : (section.GetValue<string>("FooterTextColor") ?? "#a8c0cc"),
                FooterHeadingColor = !string.IsNullOrWhiteSpace(webSetting?.FooterHeadingColor) ? webSetting.FooterHeadingColor : (section.GetValue<string>("FooterHeadingColor") ?? "#ffffff")
            };
            return View(colors);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Colors model)
        {
            if (ModelState.IsValid)
            {
                var webSetting = await _context.WebSettings.FirstOrDefaultAsync();
                if (webSetting == null)
                {
                    webSetting = new WebSetting();
                    _context.WebSettings.Add(webSetting);
                }

                webSetting.PrimaryColor = model.PrimaryColor?.Trim() ?? "#f7971e";
                webSetting.HeaderBgColor = model.HeaderBgColor?.Trim() ?? "#09425A";
                webSetting.HeaderTextColor = model.HeaderTextColor?.Trim() ?? "#ffffff";
                webSetting.HeaderHoverColor = model.HeaderHoverColor?.Trim() ?? "#ffbd30";
                webSetting.MobileNavColor = model.MobileNavColor?.Trim() ?? "#ffffff";
                webSetting.PageBgColor = model.PageBgColor?.Trim() ?? "#ffffff";
                webSetting.PageTextColor = model.PageTextColor?.Trim() ?? "#333333";
                webSetting.FooterBgColor = model.FooterBgColor?.Trim() ?? "#0f1f2e";
                webSetting.FooterTextColor = model.FooterTextColor?.Trim() ?? "#a8c0cc";
                webSetting.FooterHeadingColor = model.FooterHeadingColor?.Trim() ?? "#ffffff";

                await _context.SaveChangesAsync();

                _writableLocations.Update(opt =>
                {
                    opt.PrimaryColor = model.PrimaryColor;
                    opt.HeaderBgColor = model.HeaderBgColor;
                    opt.HeaderTextColor = model.HeaderTextColor;
                    opt.HeaderHoverColor = model.HeaderHoverColor;
                    opt.MobileNavColor = model.MobileNavColor;
                    opt.PageBgColor = model.PageBgColor;
                    opt.PageTextColor = model.PageTextColor;
                    opt.FooterBgColor = model.FooterBgColor;
                    opt.FooterTextColor = model.FooterTextColor;
                    opt.FooterHeadingColor = model.FooterHeadingColor;
                });

                TempData["_alert.type"] = "success";
                TempData["_alert.title"] = "Color combination updated successfully in Database!";
                return RedirectToAction(nameof(Index));
            }
            return View("Index", model);
        }

        public async Task<IActionResult> Reset()
        {
            var webSetting = await _context.WebSettings.FirstOrDefaultAsync();
            if (webSetting != null)
            {
                webSetting.PrimaryColor = "#f7971e";
                webSetting.HeaderBgColor = "#09425A";
                webSetting.HeaderTextColor = "#ffffff";
                webSetting.HeaderHoverColor = "#ffbd30";
                webSetting.MobileNavColor = "#ffffff";
                webSetting.PageBgColor = "#ffffff";
                webSetting.PageTextColor = "#333333";
                webSetting.FooterBgColor = "#0f1f2e";
                webSetting.FooterTextColor = "#a8c0cc";
                webSetting.FooterHeadingColor = "#ffffff";
                await _context.SaveChangesAsync();
            }

            _writableLocations.Update(opt =>
            {
                opt.PrimaryColor = "#f7971e";
                opt.HeaderBgColor = "#09425A";
                opt.HeaderTextColor = "#ffffff";
                opt.HeaderHoverColor = "#ffbd30";
                opt.MobileNavColor = "#ffffff";
                opt.PageBgColor = "#ffffff";
                opt.PageTextColor = "#333333";
                opt.FooterBgColor = "#0f1f2e";
                opt.FooterTextColor = "#a8c0cc";
                opt.FooterHeadingColor = "#ffffff";
            });

            TempData["_alert.type"] = "info";
            TempData["_alert.title"] = "Color combination reset to default!";
            return RedirectToAction(nameof(Index));
        }
    }
}
