using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;
using Hotel.FrontOffice.Data;
using Hotel.FrontOffice.Models;
using Hotel.FrontOffice.Services;

namespace Hotel.FrontOffice.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class RegisterModel : PageModel
{
    private readonly SignInManager<IdentityUser> _signInManager;

    private readonly UserManager<IdentityUser> _userManager;

    private readonly ILogger<RegisterModel> _logger;

    private readonly ApplicationDbContext _context;

    private readonly EmailService _emailService;

    public RegisterModel(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        ILogger<RegisterModel> logger,
        ApplicationDbContext context,
        EmailService emailService)
    {
        _userManager = userManager;

        _signInManager = signInManager;

        _logger = logger;

        _context = context;

        _emailService = emailService;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public IList<AuthenticationScheme>? ExternalLogins
    {
        get;
        set;
    }

    // ==========================================
    // DONNEES DU FORMULAIRE
    // ==========================================

    public class InputModel
    {
        [Required(ErrorMessage = "Le nom est obligatoire.")]
        [StringLength(100)]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = "";

        [Required(ErrorMessage = "Le prénom est obligatoire.")]
        [StringLength(100)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = "";

        [Required(ErrorMessage = "Le téléphone est obligatoire.")]
        [Phone(ErrorMessage = "Numéro de téléphone invalide.")]
        [StringLength(30)]
        [Display(Name = "Téléphone")]
        public string Telephone { get; set; } = "";

        [Required(ErrorMessage = "L'adresse e-mail est obligatoire.")]
        [EmailAddress(ErrorMessage = "Adresse e-mail invalide.")]
        [StringLength(256)]
        [Display(Name = "Adresse e-mail")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        [StringLength(
            100,
            MinimumLength = 6,
            ErrorMessage = "Le mot de passe doit contenir entre 6 et 100 caractères.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "Veuillez confirmer le mot de passe.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmer le mot de passe")]
        [Compare(
            "Password",
            ErrorMessage = "Les mots de passe ne correspondent pas.")]
        public string ConfirmPassword { get; set; } = "";
    }

    // ==========================================
    // AFFICHER LE FORMULAIRE
    // ==========================================

    public async Task OnGetAsync(string? returnUrl = null)
    {
        ReturnUrl = Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : Url.Content("~/");

        ExternalLogins =
            (await _signInManager
                .GetExternalAuthenticationSchemesAsync())
                .ToList();
    }

    // ==========================================
    // INSCRIPTION DU CLIENT
    // ==========================================

    public async Task<IActionResult> OnPostAsync(
        string? returnUrl = null)
    {
        returnUrl = Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : Url.Content("~/");

        ReturnUrl = returnUrl;

        ExternalLogins =
            (await _signInManager
                .GetExternalAuthenticationSchemesAsync())
                .ToList();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = new IdentityUser
        {
            UserName = Input.Email.Trim(),

            Email = Input.Email.Trim(),

            PhoneNumber = Input.Telephone.Trim(),

            EmailConfirmed = false,

            PhoneNumberConfirmed = false
        };

        // CREATION DU COMPTE ET DU PROFIL
        // DANS UNE MEME TRANSACTION

        try
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var result =
                await _userManager.CreateAsync(
                    user,
                    Input.Password);

            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description);
                }

                await transaction.RollbackAsync();

                return Page();
            }

            // ATTRIBUER LE ROLE CLIENT

            var roleResult =
                await _userManager.AddToRoleAsync(
                    user,
                    "Client");

            if (!roleResult.Succeeded)
            {
                foreach (var error in roleResult.Errors)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        error.Description);
                }

                await transaction.RollbackAsync();

                return Page();
            }

            // CREER LE PROFIL DANS LA TABLE CLIENTS

            var client = new Client
            {
                UtilisateurId = user.Id,

                Nom = Input.Nom.Trim(),

                Prenom = Input.Prenom.Trim(),

                Email = Input.Email.Trim(),

                Telephone = Input.Telephone.Trim(),

                Adresse = "",

                Ville = "",

                Pays = "Maroc",

                DateInscription = DateTime.Now,

                EstActif = true
            };

            _context.Clients.Add(client);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            _logger.LogInformation(
                "Un nouveau compte client a été créé.");
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erreur lors de la création du compte client.");

            _context.ChangeTracker.Clear();

            ModelState.AddModelError(
                string.Empty,
                "Une erreur est survenue pendant l'inscription.");

            return Page();
        }

        // ==========================================
        // CONFIRMATION PAR EMAIL
        // ==========================================

        bool emailEnvoye = false;

        try
        {
            var userId =
                await _userManager.GetUserIdAsync(user);

            var code =
                await _userManager
                    .GenerateEmailConfirmationTokenAsync(user);

            code = WebEncoders.Base64UrlEncode(
                Encoding.UTF8.GetBytes(code));

            var callbackUrl = Url.Page(
                "/Account/ConfirmEmail",
                pageHandler: null,
                values: new
                {
                    area = "Identity",
                    userId = userId,
                    code = code,
                    returnUrl = returnUrl
                },
                protocol: Request.Scheme);

            if (string.IsNullOrWhiteSpace(callbackUrl))
            {
                throw new InvalidOperationException(
                    "Impossible de générer le lien de confirmation.");
            }

            string prenom =
                HtmlEncoder.Default.Encode(Input.Prenom.Trim());

            string lien =
                HtmlEncoder.Default.Encode(callbackUrl);

            string contenuHtml = $@"
                <div style='font-family:Arial;
                            max-width:600px;
                            margin:auto;
                            border:1px solid #ddd;'>

                    <div style='background:#123D32;
                                color:white;
                                padding:25px;
                                text-align:center;'>

                        <h1>HOTEL MANAGEMENT</h1>

                        <p style='color:#C6A66B;'>
                            Bienvenue dans notre hôtel
                        </p>

                    </div>

                    <div style='padding:30px;
                                background:#F7F3EA;'>

                        <h2>Bienvenue {prenom} !</h2>

                        <p>
                            Merci d'avoir créé votre compte.
                        </p>

                        <p>
                            Veuillez confirmer votre adresse
                            e-mail pour accéder à nos services
                            et réserver votre séjour.
                        </p>

                        <p style='text-align:center;
                                  margin:30px 0;'>

                            <a href='{lien}'
                               style='background:#123D32;
                                      color:white;
                                      padding:15px 25px;
                                      text-decoration:none;
                                      border-radius:5px;'>

                                Confirmer mon compte

                            </a>

                        </p>

                        <p>
                            À très bientôt dans notre hôtel.
                        </p>

                    </div>

                    <div style='background:#123D32;
                                color:white;
                                text-align:center;
                                padding:15px;'>

                        Hotel Management

                    </div>

                </div>";

            await _emailService.EnvoyerEmailAsync(
                user.Email!,
                "Bienvenue - Confirmation de votre compte",
                contenuHtml);

            emailEnvoye = true;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Le compte a été créé mais l'e-mail de confirmation n'a pas été envoyé.");
        }

        if (_userManager.Options.SignIn.RequireConfirmedAccount)
        {
            if (!emailEnvoye)
            {
                TempData["MessageInscription"] =
                    "Votre compte a été créé, mais l'e-mail de confirmation n'a pas pu être envoyé. Veuillez demander un nouvel envoi.";
            }

            return RedirectToPage(
                "RegisterConfirmation",
                new
                {
                    email = user.Email,
                    returnUrl = returnUrl
                });
        }

        await _signInManager.SignInAsync(
            user,
            isPersistent: false);

        return LocalRedirect(returnUrl!);
    }
}