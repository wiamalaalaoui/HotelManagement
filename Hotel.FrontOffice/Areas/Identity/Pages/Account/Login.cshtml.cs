using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Hotel.FrontOffice.Data;

namespace Hotel.FrontOffice.Areas.Identity.Pages.Account;

[AllowAnonymous]
public class LoginModel : PageModel
{
    private readonly SignInManager<IdentityUser> _signInManager;

    private readonly UserManager<IdentityUser> _userManager;

    private readonly ILogger<LoginModel> _logger;

    private readonly ApplicationDbContext _context;

    public LoginModel(
        SignInManager<IdentityUser> signInManager,
        UserManager<IdentityUser> userManager,
        ILogger<LoginModel> logger,
        ApplicationDbContext context)
    {
        _signInManager = signInManager;
        _userManager = userManager;
        _logger = logger;
        _context = context;
    }

    [BindProperty]
    public InputModel Input { get; set; } = default!;

    public IList<AuthenticationScheme>? ExternalLogins
    {
        get;
        set;
    }

    public string? ReturnUrl { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public class InputModel
    {
        [Required(ErrorMessage = "Veuillez saisir votre adresse e-mail.")]
        [EmailAddress(ErrorMessage = "Adresse e-mail invalide.")]
        [Display(Name = "Adresse e-mail")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Veuillez saisir votre mot de passe.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string Password { get; set; } = default!;

        [Display(Name = "Se souvenir de moi")]
        public bool RememberMe { get; set; }
    }

    // AFFICHAGE DE LA PAGE DE CONNEXION

    public async Task OnGetAsync(
        string? returnUrl = null)
    {
        if (!string.IsNullOrEmpty(ErrorMessage))
        {
            ModelState.AddModelError(
                string.Empty,
                ErrorMessage);
        }

        returnUrl = Url.IsLocalUrl(returnUrl)
            ? returnUrl
            : Url.Content("~/");

        await HttpContext.SignOutAsync(
            IdentityConstants.ExternalScheme);

        ExternalLogins =
            (await _signInManager
                .GetExternalAuthenticationSchemesAsync())
                .ToList();

        ReturnUrl = returnUrl;
    }

    // TRAITEMENT DE LA CONNEXION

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

        // RECHERCHE DE L'UTILISATEUR

        var utilisateur =
            await _userManager.FindByEmailAsync(
                Input.Email.Trim());

        if (utilisateur == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Adresse e-mail ou mot de passe incorrect.");

            return Page();
        }

        // VERIFICATION DU MOT DE PASSE

        var verification =
            await _signInManager.CheckPasswordSignInAsync(
                utilisateur,
                Input.Password,
                lockoutOnFailure: true);

        if (verification.IsLockedOut)
        {
            _logger.LogWarning(
                "Tentative de connexion à un compte verrouillé.");

            return RedirectToPage("./Lockout");
        }

        if (!verification.Succeeded)
        {
            ModelState.AddModelError(
                string.Empty,
                "Connexion impossible. Vérifiez vos identifiants et la confirmation de votre adresse e-mail.");

            return Page();
        }

        // VERIFICATION DU ROLE

        bool estAdministrateur =
            await _userManager.IsInRoleAsync(
                utilisateur,
                "Administrateur");

        if (estAdministrateur)
        {
            ModelState.AddModelError(
                string.Empty,
                "Veuillez utiliser l'application BackOffice pour accéder à votre espace administrateur.");

            return Page();
        }

        bool estClient =
            await _userManager.IsInRoleAsync(
                utilisateur,
                "Client");

        if (!estClient)
        {
            ModelState.AddModelError(
                string.Empty,
                "Ce compte ne dispose pas des autorisations nécessaires.");

            return Page();
        }

        // VERIFICATION DU STATUT DU CLIENT

        var client = await _context.Clients
            .AsNoTracking()
            .FirstOrDefaultAsync(c =>
                c.UtilisateurId == utilisateur.Id);

        if (client == null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Votre profil client est introuvable. Veuillez contacter notre établissement.");

            return Page();
        }

        if (!client.EstActif)
        {
            _logger.LogWarning(
                "Tentative de connexion d'un client désactivé.");

            ModelState.AddModelError(
                string.Empty,
                "Votre compte a été désactivé. Veuillez contacter notre établissement.");

            return Page();
        }

        // VERIFICATION DE L'EMAIL

        if (!utilisateur.EmailConfirmed)
        {
            ModelState.AddModelError(
                string.Empty,
                "Veuillez confirmer votre adresse e-mail avant de vous connecter.");

            return Page();
        }

        // CONNEXION DE L'UTILISATEUR

        var resultat =
            await _signInManager.PasswordSignInAsync(
                utilisateur,
                Input.Password,
                Input.RememberMe,
                lockoutOnFailure: true);

        if (resultat.Succeeded)
        {
            _logger.LogInformation(
                "Connexion réussie d'un client.");

            return LocalRedirect(returnUrl!);
        }

        // AUTHENTIFICATION A DEUX FACTEURS

        if (resultat.RequiresTwoFactor)
        {
            return RedirectToPage(
                "./LoginWith2fa",
                new
                {
                    ReturnUrl = returnUrl,
                    RememberMe = Input.RememberMe
                });
        }

        // COMPTE VERROUILLE

        if (resultat.IsLockedOut)
        {
            _logger.LogWarning(
                "Le compte utilisateur est verrouillé.");

            return RedirectToPage("./Lockout");
        }

        ModelState.AddModelError(
            string.Empty,
            "La connexion a échoué. Veuillez réessayer.");

        return Page();
    }
}