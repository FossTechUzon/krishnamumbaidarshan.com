using System.Linq;
using System.Threading.Tasks;
using FossTech.Data;
using FossTech.Extensions;
using FossTech.Helpers;
using FossTech.Models;
using FossTech.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FossTech.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly IEmailConfiguration _emailConfiguration;
        private ITemplateHelper _templateHelper;
        private readonly ApplicationDbContext _context;



        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager, IEmailService emailService, IEmailConfiguration emailConfiguration, ITemplateHelper templateHelper, ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
            _emailConfiguration = emailConfiguration;
            _templateHelper = templateHelper;
            _context = context;
        }
        
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            ApplicationUser user = await _userManager.GetUserAsync(HttpContext.User);
            return View(user);
        }
        [HttpPost]
        public async Task<IActionResult> Index(UpdateProfile profile)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser user = await _userManager.GetUserAsync(HttpContext.User);
                user.Email = profile.Email;
                user.FirstName = profile.FirstName;
                user.LastName = profile.LastName;
                user.UserName = profile.Email;
                user.PhoneNumber = profile.PhoneNumber;

                await _userManager.UpdateAsync(user);

                return View().WithSuccess("Profile has been updated.", null);
            }

            return View().WithWarning("Please fill correct details.", null);
        }

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            ApplicationUser user = await _userManager.GetUserAsync(HttpContext.User);
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> Profile(UpdateProfile profile)
        {
            if (ModelState.IsValid)
            {
                ApplicationUser user = await _userManager.GetUserAsync(HttpContext.User);
                user.Email = profile.Email;
                user.FirstName = profile.FirstName;
                user.LastName = profile.LastName;
                user.UserName = profile.Email;
                await _userManager.UpdateAsync(user);

                return View().WithSuccess("Profile has been updated.", null);
            }

            return View().WithWarning("Please fill correct details.", null);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string returnUrl)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            ViewBag.ReturnUrl = returnUrl;

            var businessProfile = await _context.BusinessProfile.FirstOrDefaultAsync();
            var logo = await _context.Logos.FirstOrDefaultAsync();
            var Vendor = await _context.Vendors.ToListAsync();
            var model = new Login
            {
                BusinessProfile = businessProfile,
                Logo = logo,
                Vendors = Vendor
            };

            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(Login model, string returnUrl = null)
        {

            returnUrl = returnUrl ?? Url.Content("~/");

            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    return LocalRedirect(returnUrl).WithSuccess("You are now logged In.", null);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                }
            }
            ViewBag.ReturnUrl = returnUrl;

            var businessProfile = await _context.BusinessProfile.FirstOrDefaultAsync();
            var logo = await _context.Logos.FirstOrDefaultAsync();
            var Vendor = await _context.Vendors.ToListAsync();
            model.BusinessProfile = businessProfile;
            model.Logo = logo;
            model.Vendors = Vendor;

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(HomeController.Index), "Home").WithSuccess("You are now logged Out.", null);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Register(string returnUrl = null)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home").WithSuccess("","Already Logged In.");
            }
          
            var model = new Register()
            {
                BusinessProfile = await _context.BusinessProfile.FirstOrDefaultAsync(),
                Logo = await _context.Logos.FirstOrDefaultAsync(),
                Vendors = await _context.Vendors.ToListAsync(),
        };

            ViewBag.ReturnUrl = returnUrl;
            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Register model, string returnUrl = null)
        {
            returnUrl = returnUrl ?? Url.Content("~/");
            if (ModelState.IsValid)
            {
                var user = new ApplicationUser { UserName = model.Email, Email = model.Email, FirstName = model.FirstName, LastName = model.LastName };
                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    //                    var callbackUrl = Url.Page(
                    //                        "/Account/ConfirmEmail",
                    //                        pageHandler: null,
                    //                        values: new { userId = user.Id, code = code },
                    //                        protocol: Request.Scheme);

                    //                    await _emailSender.SendEmailAsync(model.Email, "Confirm your email",
                    //                        $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

                    await _signInManager.SignInAsync(user, isPersistent: false);

                    return LocalRedirect(returnUrl).WithSuccess("Your Account has been registered.", null);
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            var businessProfile = await _context.BusinessProfile.FirstOrDefaultAsync();
            var Vendor = await _context.Vendors.ToListAsync();
            model.BusinessProfile = businessProfile;
            model.Logo = await _context.Logos.FirstOrDefaultAsync();
            model.Vendors = Vendor;

            return View(model).WithError("Please Fill the correct Details.", null);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPassword()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPassword forgotPassword)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(forgotPassword.Email);
                if (user == null)
                {
                    return RedirectToAction("ForgotPasswordConfirmation");
                }
                var code = await _userManager.GeneratePasswordResetTokenAsync(user);

                var callbackUrl = Url.Action("ResetPassword", "Account",
                    new { code }, HttpContext.Request.Scheme);


                EmailService.EmailMessage emailMessage = new EmailService.EmailMessage
                {
                    FromAddress = new EmailService.EmailAddress
                    {
                        Name = "Unique Creation",
                        Address = _emailConfiguration.SmtpUsername
                    },
                    ToAddress = new EmailService.EmailAddress
                    {
                        Name = user.FirstName + user.LastName,
                        Address = user.Email
                    },
                    Subject = "Reset your password!",
                    Content = await _templateHelper.GetTemplateHtmlAsStringAsync("Templates/ResetPassword", callbackUrl)
                };

                _emailService.Send(emailMessage);

                return RedirectToAction("ForgotPasswordConfirmation");
            }
            return View();

        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ForgotPasswordConfirmation()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword(string code)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            if (code == null)
            {
                return BadRequest("A code must be supplied for password reset.");
            }

            var model = new RestPassword
            {
                Code = code
            };

            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(RestPassword Input)
        {
            if (!ModelState.IsValid)
            {
                return View(Input);
            }

            var user = await _userManager.FindByEmailAsync(Input.Email);
            if (user == null)
            {
                // Don't reveal that the user does not exist
                return RedirectToAction("ResetPasswordConfirmation");
            }

            var result = await _userManager.ResetPasswordAsync(user, Input.Code, Input.Password);
            if (result.Succeeded)
            {
                return RedirectToAction("ResetPasswordConfirmation");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
            return View(Input);
        }


        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPasswordConfirmation()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        public async Task<ActionResult> ConfirmEmail(string userId, string code)
        {
            if (userId == null || code == null)
            {
                return BadRequest();
            }

            var user = await _userManager.Users.Where(u => u.Id == userId).FirstOrDefaultAsync();
            if (user == null)
            {
                return BadRequest();
            }

            var result = await _userManager.ConfirmEmailAsync(user, code);
            if (result.Succeeded)
            {
                return View();
            }
            return View();
        }
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
